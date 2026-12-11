using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;
using OccupancyMonitor.Styles;
using OccupancyMonitor.Controls;

namespace OccupancyMonitor.Forms
{
    public partial class ucUserProfile : UserControl
    {
        private readonly UserService _service;
        private readonly Dictionary<int, User> _usersById = new Dictionary<int, User>();
        private readonly Dictionary<int, UserProfile> _profilesById = new Dictionary<int, UserProfile>();
        private List<UserManagementRow> _allRows = new List<UserManagementRow>();
        private List<UserRole> _adminRoles = new List<UserRole>();
        private readonly ClientGridSort<UserManagementRow> _sort;
        private int? _selectedUserId;
        private bool _isBusy;
        private bool _isSaving;
        private bool _refreshDeferred;
        private bool _bindingFilters;
        private int? _selectionBeforeAdd;
        private UserFormMode _formMode = UserFormMode.View;

        private enum UserFormMode
        {
            View,
            Add,
            Edit
        }
        public bool HasOpenEditor => _formMode != UserFormMode.View;

        public ucUserProfile()
        {
            InitializeComponent();
            AutoScrollMinSize = new Size(985, 626);
            dgvUserManagement.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUserManagement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _pager.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        public ucUserProfile(UserService service) : this()
        {
            _pager.PageChanged += (sender, args) => ApplyFilters();
            _sort = new ClientGridSort<UserManagementRow>(dgvUserManagement, () => ApplyFilters(true));




            _service = service ?? throw new ArgumentNullException(nameof(service));

            txtPassword.UseSystemPasswordChar = true;
            txtUsername.MaxLength = 50;
            txtFirstName.MaxLength = 50;
            txtMiddleName.MaxLength = 50;
            txtLastName.MaxLength = 50;
            txtContactNumber.MaxLength = 20;
            cbStatus.Items.AddRange(new object[] { "ACTIVE", "INACTIVE" });
            cbStatus.SelectedItem = "ACTIVE";
            txtFirstName.TextChanged += UpdateNewFullName;
            txtMiddleName.TextChanged += UpdateNewFullName;
            txtLastName.TextChanged += UpdateNewFullName;

            dgvUserManagement.AutoGenerateColumns = true;
            dgvUserManagement.MultiSelect = false;
            dgvUserManagement.ReadOnly = true;
            dgvUserManagement.SelectionChanged += dgvUserManagement_SelectionChanged;
            kryptonTextBox1.TextChanged += FilterControls_Changed;
            kryptonComboBox1.SelectedIndexChanged += FilterControls_Changed;

            UpdateControlStates();
        }

        private async void ucUserProfile_Load(object sender, EventArgs e)
        {
            if (_service == null) return;
            await RefreshUsersAsync();
        }

        public Task<bool> RefreshDataAsync() { return RefreshUsersAsync(); }

        private async Task<bool> RefreshUsersAsync(bool allowEditing = false, bool showErrors = true)
        {
            if (_isBusy || (_formMode != UserFormMode.View && !allowEditing))
            {
                _refreshDeferred = true;
                return false;
            }
            _isBusy = true;
            UpdateControlStates();
            try
            {
                var users = await _service.GetUsersAsync(null);
                var profiles = await _service.GetProfilesAsync(null);
                var roles = await _service.GetRolesAsync(null);
                if (IsDisposed || Disposing) return false;

                _usersById.Clear();
                foreach (var user in users)
                {
                    _usersById[user.user_id] = user;
                }

                _profilesById.Clear();
                foreach (var profile in profiles)
                {
                    _profilesById[profile.user_id] = profile;
                }

                _adminRoles = roles
                    .Where(role => string.Equals(role.role_name, "ADMIN", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                ConfigureRoleControls(roles);

                var roleNames = roles.ToDictionary(role => role.role_id, role => role.role_name);
                _allRows = users.Select(user =>
                {
                    UserProfile profile;
                    _profilesById.TryGetValue(user.user_id, out profile);
                    string roleName;
                    roleNames.TryGetValue(user.role_id, out roleName);
                    return new UserManagementRow
                    {
                        UserId = user.user_id,
                        Username = user.username,
                        FullName = user.full_name,
                        //FirstName = profile == null ? string.Empty : profile.first_name,
                        //MiddleName = profile == null ? string.Empty : profile.middle_name,
                        //LastName = profile == null ? string.Empty : profile.last_name,
                        ContactNumber = profile == null ? string.Empty : profile.contact_number,
                        //Role = roleName ?? user.role_id.ToString(),
                        Status = user.status,
                        //CreatedAt = user.created_at
                    };
                }).ToList();

                ApplyFilters();
                _refreshDeferred = false;
                return true;
            }
            catch (AuthenticationSessionEndedException) { return false; }
            catch (Exception ex)
            {
                if (showErrors) ShowApiError(ex);
                return false;
            }
            finally
            {
                _isBusy = false;
                UpdateControlStates();
            }
        }

        private void ConfigureRoleControls(List<UserRole> roles)
        {
            int? selectedRoleId = cbRole.SelectedValue as int?;
            string selectedFilter = kryptonComboBox1.SelectedItem as string;
            _bindingFilters = true;
            try
            {
            var roleNames = roles.Select(role => role.role_name).Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(name => name).ToList();

            cbRole.DataSource = null;
            cbRole.DisplayMember = "role_name";
            cbRole.ValueMember = "role_id";
            cbRole.DataSource = _adminRoles;
            if (cbRole.Items.Count > 0)
            {
                cbRole.SelectedValue = selectedRoleId ?? _adminRoles[0].role_id;
            }

            // Selecting the filter raises SelectedIndexChanged and clears the editor.
            // Bind the editor's role list first so that handler can select a valid item.
            kryptonComboBox1.Items.Clear();
            kryptonComboBox1.Items.Add("All Roles");
            kryptonComboBox1.Items.AddRange(roleNames.Cast<object>().ToArray());
            kryptonComboBox1.SelectedItem = selectedFilter ?? "All Roles";
            if (kryptonComboBox1.SelectedIndex < 0) kryptonComboBox1.SelectedIndex = 0;
            }
            finally { _bindingFilters = false; }
        }

        private void ApplyFilters(bool resetPage = false, int? selectUserId = null)
        {
            int? selectedId = selectUserId ?? _selectedUserId;
            var search = kryptonTextBox1.Text.Trim();
            var roleFilter = kryptonComboBox1.SelectedItem as string;
            var rows = _allRows.Where(row =>
                (string.IsNullOrWhiteSpace(search) ||
                    Contains(row.Username, search) || Contains(row.FullName, search) ||
                    Contains(row.FirstName, search) || Contains(row.MiddleName, search) ||
                    Contains(row.LastName, search) || Contains(row.ContactNumber, search)) &&
                (string.IsNullOrWhiteSpace(roleFilter) || roleFilter == "All Roles" ||
                    string.Equals(row.Role, roleFilter, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            rows = _sort.Sort(rows);

            _pager.SetTotalItems(rows.Count, resetPage);
            if (selectedId.HasValue)
            {
                int index = rows.FindIndex(row => row.UserId == selectedId.Value);
                if (index >= 0) _pager.ShowItemAt(index);
            }
            rows = rows.Skip((_pager.CurrentPage - 1) * _pager.PageSize)
                .Take(_pager.PageSize).ToList();

            dgvUserManagement.SelectionChanged -= dgvUserManagement_SelectionChanged;
            dgvUserManagement.DataSource = null;
            dgvUserManagement.DataSource = rows;
            ConfigureGridColumns();
            _sort.ApplySortGlyph();
            dgvUserManagement.ClearSelection();
            if (selectedId.HasValue)
            {
                foreach (DataGridViewRow row in dgvUserManagement.Rows)
                {
                    var item = row.DataBoundItem as UserManagementRow;
                    if (item == null || item.UserId != selectedId.Value) continue;
                    row.Selected = true;
                    if (row.Cells.Count > 0) dgvUserManagement.CurrentCell = row.Cells[0];
                    break;
                }
            }
            dgvUserManagement.SelectionChanged += dgvUserManagement_SelectionChanged;
            if (_formMode == UserFormMode.View)
            {
                _selectedUserId = null;
                if (dgvUserManagement.SelectedRows.Count > 0) dgvUserManagement_SelectionChanged(this, EventArgs.Empty);
                else ClearEditorFields();
            }
        }

        private void ConfigureGridColumns()
        {
            dgvUserManagement.CurrentCell = null;

            dgvUserManagement.Columns[nameof(UserManagementRow.UserId)].Visible = false;
            dgvUserManagement.Columns[nameof(UserManagementRow.FirstName)].Visible = false;
            dgvUserManagement.Columns[nameof(UserManagementRow.MiddleName)].Visible = false;
            dgvUserManagement.Columns[nameof(UserManagementRow.LastName)].Visible = false;
            dgvUserManagement.Columns[nameof(UserManagementRow.CreatedAt)].Visible = false;
            dgvUserManagement.Columns[nameof(UserManagementRow.Role)].Visible = false;

            if (dgvUserManagement.Columns.Count == 0) return;
            dgvUserManagement.Columns[nameof(UserManagementRow.UserId)].HeaderText = "ID";
            dgvUserManagement.Columns[nameof(UserManagementRow.FullName)].HeaderText = "Full Name";
            dgvUserManagement.Columns[nameof(UserManagementRow.FirstName)].HeaderText = "First Name";
            dgvUserManagement.Columns[nameof(UserManagementRow.MiddleName)].HeaderText = "Middle Name";
            dgvUserManagement.Columns[nameof(UserManagementRow.LastName)].HeaderText = "Last Name";
            dgvUserManagement.Columns[nameof(UserManagementRow.ContactNumber)].HeaderText = "Contact Number";
            dgvUserManagement.Columns[nameof(UserManagementRow.CreatedAt)].HeaderText = "Created At";
            dgvUserManagement.Columns[nameof(UserManagementRow.CreatedAt)].DefaultCellStyle.Format = "yyyy-MM-dd";
        }

        private static bool Contains(string value, string term)
        {
            return !string.IsNullOrEmpty(value) && value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void FilterControls_Changed(object sender, EventArgs e)
        {
            if (_bindingFilters) return;
            ApplyFilters(true);
        }

        private void dgvUserManagement_SelectionChanged(object sender, EventArgs e)
        {
            if (_formMode != UserFormMode.View) return;
            var row = dgvUserManagement.SelectedRows.Count == 0
                ? null
                : dgvUserManagement.SelectedRows[0].DataBoundItem as UserManagementRow;
            if (row == null)
            {
                return;
            }

            User user;
            if (!_usersById.TryGetValue(row.UserId, out user)) return;
            UserProfile profile;
            _profilesById.TryGetValue(row.UserId, out profile);

            _selectedUserId = user.user_id;
            txtUsername.Text = user.username;
            txtFullname.Text = user.full_name;
            txtPassword.Clear();
            txtFirstName.Text = profile == null ? string.Empty : profile.first_name;
            txtMiddleName.Text = profile == null ? string.Empty : profile.middle_name;
            txtLastName.Text = profile == null ? string.Empty : profile.last_name;
            txtContactNumber.Text = profile == null ? string.Empty : profile.contact_number;
            cbRole.SelectedValue = user.role_id;
            var matchingStatus = cbStatus.Items.Cast<object>()
                .FirstOrDefault(item => string.Equals(item.ToString(), user.status, StringComparison.OrdinalIgnoreCase));
            if (matchingStatus == null && !string.IsNullOrWhiteSpace(user.status))
            {
                cbStatus.Items.Add(user.status);
                matchingStatus = user.status;
            }
            cbStatus.SelectedItem = matchingStatus;
            dtpCreatedAt.Value = user.created_at < dtpCreatedAt.MinDate || user.created_at > dtpCreatedAt.MaxDate
                ? DateTime.Today
                : user.created_at;
        }


        private bool TryReadEditor(bool creating, out User user, out UserProfile profile, out string password)
        {
            user = null;
            profile = null;
            password = txtPassword.Text;
            var username = txtUsername.Text.Trim();
            var firstName = txtFirstName.Text.Trim();
            var middleName = txtMiddleName.Text.Trim();
            var lastName = txtLastName.Text.Trim();
            var contactNumber = txtContactNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("Username, first name, and last name are required.");
                return false;
            }
            if (username.Length > 50 || firstName.Length > 50 || middleName.Length > 50 || lastName.Length > 50 || contactNumber.Length > 20)
            {
                MessageBox.Show("Username and names must not exceed 50 characters; contact number must not exceed 20 characters.");
                return false;
            }
            if ((creating && password.Length < 8) || (!creating && password.Length > 0 && password.Length < 8))
            {
                MessageBox.Show("Password must contain at least 8 characters.");
                return false;
            }
            if (cbRole.SelectedItem == null)
            {
                MessageBox.Show("Select an ADMIN role.");
                return false;
            }

            var role = cbRole.SelectedItem as UserRole;
            if (role == null)
            {
                MessageBox.Show("Select an ADMIN role.");
                return false;
            }

            var fullName = creating
                ? string.Join(" ", new[] { firstName, middleName, lastName }.Where(value => !string.IsNullOrWhiteSpace(value)))
                : _usersById[_selectedUserId.Value].full_name;
            if (fullName != null && fullName.Length > 100)
            {
                MessageBox.Show("Full name must not exceed 100 characters.");
                return false;
            }
            if (creating) txtFullname.Text = fullName;
            user = new User
            {
                user_id = _selectedUserId.GetValueOrDefault(),
                username = username,
                full_name = fullName,
                role_id = role.role_id,
                status = cbStatus.SelectedItem == null ? "ACTIVE" : cbStatus.SelectedItem.ToString(),
                created_at = creating ? DateTime.Now : DateTime.MinValue
            };
            profile = new UserProfile
            {
                user_id = user.user_id,
                first_name = firstName,
                middle_name = string.IsNullOrWhiteSpace(middleName) ? null : middleName,
                last_name = lastName,
                contact_number = string.IsNullOrWhiteSpace(contactNumber) ? null : contactNumber
            };
            return true;
        }

        private void ClearEditorFields()
        {
            txtUsername.Clear();
            txtFullname.Clear();
            txtPassword.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            txtContactNumber.Clear();
            if (cbRole.Items.Count > 0) cbRole.SelectedIndex = 0;
            cbStatus.SelectedItem = "ACTIVE";
            dtpCreatedAt.Value = DateTime.Today;
        }

        private void UpdateNewFullName(object sender, EventArgs e)
        {
            if (_formMode != UserFormMode.Add) return;
            txtFullname.Text = string.Join(" ", new[] {
                txtFirstName.Text.Trim(), txtMiddleName.Text.Trim(), txtLastName.Text.Trim()
            }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        private void ResetToDefaultState()
        {
            SetFormMode(UserFormMode.View);
            ApplyFilters(false, _selectedUserId ?? _selectionBeforeAdd);
        }

        private void SetFormMode(UserFormMode mode)
        {
            _formMode = mode;
            UpdateControlStates();
        }

        private void SetBusy(bool busy)
        {
            _isSaving = busy;
            UpdateControlStates();
        }

        private void UpdateControlStates()
        {
            var busy = _isBusy || _isSaving;
            var editing = _formMode != UserFormMode.View;
            btnAdd.Enabled = !busy && !editing;
            btnEdit.Enabled = !busy && !editing && _selectedUserId.HasValue;
            btnDelete.Enabled = !busy && !editing && _selectedUserId.HasValue;
            btnSave.Enabled = !busy && editing;
            btnCancel.Enabled = !busy && editing;
            dgvUserManagement.Enabled = !busy && !editing;
            kryptonTextBox1.Enabled = !busy && !editing;
            kryptonComboBox1.Enabled = !busy && !editing;
            _pager.Enabled = !busy && !editing;

            var inputEnabled = !busy && editing;
            txtUsername.Enabled = inputEnabled;
            txtPassword.Enabled = inputEnabled;
            txtFirstName.Enabled = inputEnabled;
            txtMiddleName.Enabled = inputEnabled;
            txtLastName.Enabled = inputEnabled;
            txtContactNumber.Enabled = inputEnabled;
            cbRole.Enabled = inputEnabled;
            cbStatus.Enabled = inputEnabled;
            txtFullname.Enabled = false;
            dtpCreatedAt.Enabled = false;
        }

        private static void ShowApiError(Exception exception)
        {
            var apiException = exception as ApiException;
            var message = apiException == null ? exception.Message : apiException.GetDisplayMessage();
            MessageBox.Show(message, "User Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

    
        private async void CancelButton_Click(object sender, EventArgs e)
        {
            if (_formMode == UserFormMode.View || _isBusy || _isSaving) return;
            ResetToDefaultState();
            if (_refreshDeferred) await RefreshUsersAsync();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (_formMode != UserFormMode.View || _isBusy || _isSaving) return;
            _selectionBeforeAdd = _selectedUserId;
            _selectedUserId = null;
            ClearEditorFields();
            SetFormMode(UserFormMode.Add);
            txtUsername.Focus();
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (_formMode != UserFormMode.View || _isBusy || _isSaving) return;
            if (!_selectedUserId.HasValue)
            {
                MessageBox.Show("Select a user to edit.");
                return;
            }

            SetFormMode(UserFormMode.Edit);
            txtUsername.Focus();
        }

        private async void DeleteButton_Click(object sender, EventArgs e)
        {
            if (_isSaving || _isBusy || _formMode != UserFormMode.View || !_selectedUserId.HasValue)
            {
                MessageBox.Show("Select a user to delete.");
                return;
            }

            var user = _usersById[_selectedUserId.Value];
            var confirmed = MessageBox.Show(
                "Permanently delete user '" + user.username + "'?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmed != DialogResult.Yes) return;

            SetBusy(true);
            try
            {
                await _service.DeleteUserAsync(user.user_id, null);
                _selectedUserId = null;
                bool refreshed = await RefreshUsersAsync(showErrors: false);
                MessageBox.Show(refreshed ? "User deleted successfully." :
                    "User deleted, but the list could not be refreshed. Reopen this page to reload it.",
                    "User Management", MessageBoxButtons.OK,
                    refreshed ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (AuthenticationSessionEndedException) { }
            catch (Exception ex) when (ex is HttpRequestException || ex is JsonException || ex is InvalidOperationException)
            {
                ShowApiError(ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void SaveButton_Click(object sender, EventArgs e)
        {
            if (_isSaving || _isBusy || _formMode == UserFormMode.View)
            {
                return;
            }

            User user;
            UserProfile profile;
            string password;
            var creating = _formMode == UserFormMode.Add;
            if (!TryReadEditor(creating, out user, out profile, out password)) return;
            if (!creating)
            {
                user.user_id = _selectedUserId.Value;
                user.created_at = _usersById[user.user_id].created_at;
            }
            else if (_adminRoles.Count == 0)
            {
                MessageBox.Show("The API has no ADMIN role available for user creation.");
                return;
            }

            SetBusy(true);
            try
            {
                string successMessage;
                if (creating)
                {
                    var created = await _service.CreateUserAsync(user, profile, password, null);
                    _selectedUserId = created.user_id;
                    successMessage = "User and profile created successfully.";
                }
                else
                {
                    await _service.UpdateUserAsync(
                        user, profile, password, _profilesById.ContainsKey(user.user_id), null);
                    successMessage = "User and profile updated successfully.";
                }
                SetFormMode(UserFormMode.View);
                bool refreshed = await RefreshUsersAsync(showErrors: false);
                MessageBox.Show(refreshed ? successMessage :
                    "Changes were saved, but current records could not be reloaded. Reopen this page to refresh.",
                    "User Management", MessageBoxButtons.OK,
                    refreshed ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (AuthenticationSessionEndedException) { }
            catch (UserWriteOperationException ex)
            {
                bool refreshed = true;
                if (ex.AccountSaved || ex.OutcomeUncertain)
                    refreshed = await RefreshUsersAsync(allowEditing: true, showErrors: false);
                MessageBox.Show(ex.Message + (refreshed ?
                    " Current records were reloaded; review them before saving again." :
                    " Current records could not be reloaded; reopen this page before saving again."),
                    "User Management", MessageBoxButtons.OK,
                    ex.AccountSaved || ex.OutcomeUncertain ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is JsonException || ex is InvalidOperationException)
            {
                ShowApiError(ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

    }
}
