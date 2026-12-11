using System;
using System.Threading.Tasks;

namespace OccupancyMonitor.Services
{
    public interface IAuthenticationSession : IDisposable
    {
        bool IsActive { get; }
        event EventHandler TokenRenewed;
        event EventHandler AuthenticationEnded;
        Task<string> GetAccessTokenAsync();
        Task<AccessTokenSnapshot> GetAccessTokenSnapshotAsync();
        Task<string> RenewAfterUnauthorizedAsync(string rejectedAccessToken);
        void Invalidate();
        string BeginLogout();
    }

    public sealed class AccessTokenSnapshot
    {
        public AccessTokenSnapshot(string token, int generation)
        {
            Token = token;
            Generation = generation;
        }

        public string Token { get; private set; }
        public int Generation { get; private set; }
    }

    public sealed class AuthenticationSessionEndedException : Exception
    {
        public AuthenticationSessionEndedException()
            : base("The authentication session has ended. Sign in again.") { }
    }
}
