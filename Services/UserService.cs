using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using OccupancyMonitor.Models;

namespace OccupancyMonitor.Services
{
    public sealed class UserWriteOperationException : Exception
    {
        public bool AccountSaved { get; }
        public bool OutcomeUncertain { get; }

        public UserWriteOperationException(string message, bool accountSaved,
            bool outcomeUncertain, Exception innerException)
            : base(message, innerException)
        {
            AccountSaved = accountSaved;
            OutcomeUncertain = outcomeUncertain;
        }
    }

    public class UserService
    {
        private readonly ApiClient _apiClient;

        public UserService(ApiClient apiClient)
        {
            _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        }

        public async Task<List<User>> GetUsersAsync(string accessToken)
        {
            var users = await _apiClient.GetAsync<List<User>>("users", accessToken);
            return users ?? new List<User>();
        }

        public async Task<List<UserProfile>> GetProfilesAsync(string accessToken)
        {
            var profiles = await _apiClient.GetAsync<List<UserProfile>>("user_profiles", accessToken);
            return profiles ?? new List<UserProfile>();
        }

        public async Task<List<UserRole>> GetRolesAsync(string accessToken)
        {
            var roles = await _apiClient.GetAsync<List<UserRole>>("roles", accessToken);
            return roles ?? new List<UserRole>();
        }

        public async Task<User> CreateUserAsync(
            User user, UserProfile profile, string password, string accessToken)
        {
            var request = ToUserWriteRequest(user, password);

            User createdUser;
            try
            {
                createdUser = await _apiClient.PostAsync<UserWriteRequest, User>(
                    "users", request, accessToken);
            }
            catch (AuthenticationSessionEndedException) { throw; }
            catch (Exception error)
            {
                throw AccountRequestFailure(error);
            }
            if (createdUser == null || createdUser.user_id <= 0)
            {
                throw new UserWriteOperationException(
                    "The account response did not include a user ID. Its saved state must be checked before another attempt.",
                    false, true, null);
            }

            var profileRequest = ToProfileRequest(createdUser.user_id, profile);
            try
            {
                await _apiClient.PostAsync<UserProfileRequest, UserProfile>(
                    "user_profiles", profileRequest, accessToken);
            }
            catch (AuthenticationSessionEndedException) { throw; }
            catch (Exception profileError)
            {
                throw new UserWriteOperationException(
                    "The account was created. The profile " +
                    (IsConfirmedRejection(profileError) ? "was rejected." : "outcome is uncertain."),
                    true, !IsConfirmedRejection(profileError), profileError);
            }

            return createdUser;
        }

        public async Task UpdateUserAsync(
            User user, UserProfile profile, string password, bool profileExists, string accessToken)
        {
            var userRequest = ToUserWriteRequest(user, password);
            try
            {
                await _apiClient.PutAsync<UserWriteRequest, User>(
                    "users/" + user.user_id, userRequest, accessToken);
            }
            catch (AuthenticationSessionEndedException) { throw; }
            catch (Exception error)
            {
                throw AccountRequestFailure(error);
            }
            try
            {
                var profileRequest = ToProfileRequest(user.user_id, profile);
                if (profileExists)
                {
                    await _apiClient.PutAsync<UserProfileRequest, UserProfile>(
                        "user_profiles/" + user.user_id, profileRequest, accessToken);
                }
                else
                {
                    await _apiClient.PostAsync<UserProfileRequest, UserProfile>(
                        "user_profiles", profileRequest, accessToken);
                }
            }
            catch (AuthenticationSessionEndedException) { throw; }
            catch (Exception profileError)
            {
                throw new UserWriteOperationException(
                    "Account changes were saved. The profile " +
                    (IsConfirmedRejection(profileError) ? "was rejected." : "outcome is uncertain."),
                    true, !IsConfirmedRejection(profileError), profileError);
            }
        }

        private static UserWriteOperationException AccountRequestFailure(Exception error)
        {
            bool uncertain = !IsConfirmedRejection(error);
            return new UserWriteOperationException(uncertain ?
                "The account request outcome is uncertain. Check the current records before another attempt." :
                "The account request was rejected; no profile request was sent.",
                false, uncertain, error);
        }

        private static bool IsConfirmedRejection(Exception error)
        {
            var api = error as ApiException;
            return api != null && (int)api.StatusCode >= 400 &&
                (int)api.StatusCode < 500 && api.StatusCode != HttpStatusCode.RequestTimeout &&
                (int)api.StatusCode != 429;
        }

        public Task<object> DeleteUserAsync(int userId, string accessToken)
        {
            return _apiClient.DeleteAsync<object>("users/" + userId, accessToken);
        }

        public Task<User> ChangeAccountStatusAsync(int userId, string action)
        {
            if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
            if (action != "approve" && action != "reject" &&
                action != "activate" && action != "deactivate")
                throw new ArgumentException("Unsupported account action.", nameof(action));
            return _apiClient.PostAsync<object, User>("users/" + userId + "/" + action,
                new { });
        }

        private static UserProfileRequest ToProfileRequest(int userId, UserProfile profile)
        {
            return new UserProfileRequest
            {
                user_id = userId,
                first_name = profile.first_name,
                middle_name = profile.middle_name,
                last_name = profile.last_name,
                contact_number = profile.contact_number
            };
        }

        private static UserWriteRequest ToUserWriteRequest(User user, string password)
        {
            return new UserWriteRequest
            {
                username = user.username,
                password = password,
                full_name = user.full_name,
                role_id = user.role_id,
                status = user.status
            };
        }
    }
}
