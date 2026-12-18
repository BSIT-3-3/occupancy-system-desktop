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
        private static readonly Font StatusFont = new Font("Segoe UI", 9F, FontStyle.Bold);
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
            cbStatus.Items.AddRange(new object[] { "Active", "Inactive", "Pending approval", "Rejected" });
            if (_formMode == UserFormMode.View) cbStatus.SelectedIndex = -1;
            else cbStatus.SelectedItem = "Active";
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
                        Role = roleName ?? "Unknown",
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
            kryptonComboBox1.Items.AddRange(new object[] {
                "All statuses", "Pending approval", "Active", "Inactive", "Rejected" });
            kryptonComboBox1.SelectedItem = selectedFilter ?? "All statuses";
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
                (string.IsNullOrWhiteSpace(roleFilter) || roleFilter == "All statuses" ||
                    string.Equals(DisplayStatus(row.Status), roleFilter, StringComparison.OrdinalIgnoreCase)))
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
            try
            {
                dgvUserManagement.DataSource = null;
                dgvUserManagement.DataSource = rows;
                ConfigureGridColumns();
                _sort.ApplySortGlyph();
                dgvUserManagement.ClearSelection();

                DataGridViewRow selectedRow = null;
                if (selectedId.HasValue)
                    selectedRow = dgvUserManagement.Rows.Cast<DataGridViewRow>()
                        .FirstOrDefault(row => (row.DataBoundItem as UserManagementRow)?.UserId == selectedId.Value);
                // A changed status may remove the previous user from the active filter.
                // Show the first remaining account, or clear the details if none remain.
                if (selectedRow == null && _formMode == UserFormMode.View && dgvUserManagement.Rows.Count > 0)
                    selectedRow = dgvUserManagement.Rows[0];
                if (selectedRow != null)
                {
                    var visibleCell = selectedRow.Cells.Cast<DataGridViewCell>()
                        .FirstOrDefault(cell => cell.OwningColumn.Visible);
                    if (visibleCell != null)
                    {
                        dgvUserManagement.CurrentCell = visibleCell;
                        selectedRow.Selected = true;
                    }
                }
            }
            finally
            {
                dgvUserManagement.SelectionChanged += dgvUserManagement_SelectionChanged;
            }
            if (_formMode == UserFormMode.View)
            {
                _selectedUserId = null;
                if (dgvUserManagement.SelectedRows.Count > 0) dgvUserManagement_SelectionChanged(this, EventArgs.Empty);
                else ClearEditorFields();
            }
            UpdateControlStates();
        }

        private void ConfigureGridColumns()
        {
            dgvUserManagement.CurrentCell = null;
            if (dgvUserManagement.Columns.Count == 0) return;

            dgvUserManagement.Columns[nameof(UserManagementRow.UserId)].Visible = false;
            dgvUserManagement.Columns[nameof(UserManagementRow.FirstName)].Visible = false;
            dgvUserManagement.Columns[nameof(UserManagementRow.MiddleName)].Visible = false;
            dgvUserManagement.Columns[nameof(UserManagementRow.LastName)].Visible = false;
            dgvUserManagement.Columns[nameof(UserManagementRow.CreatedAt)].Visible = false;
            dgvUserManagement.Columns[nameof(UserManagementRow.ContactNumber)].Visible = false;

            dgvUserManagement.Columns[nameof(UserManagementRow.UserId)].HeaderText = "ID";
            dgvUserManagement.Columns[nameof(UserManagementRow.FullName)].HeaderText = "Full Name";
            dgvUserManagement.Columns[nameof(UserManagementRow.Role)].HeaderText = "Role";
            dgvUserManagement.Columns[nameof(UserManagementRow.Status)].HeaderText = "Account status";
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

        private static string DisplayStatus(string status)
        {
            switch ((status ?? "").ToUpperInvariant())
            {
                case "PENDING_APPROVAL": return "Pending approval";
                case "ACTIVE": return "Active";
                case "INACTIVE": return "Inactive";
                case "REJECTED": return "Rejected";
                default: return "Unknown";
            }
        }

        private void dgvUserManagement_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                dgvUserManagement.Columns[e.ColumnIndex].DataPropertyName != nameof(UserManagementRow.Status))
                return;
            string status = e.Value as string;
            e.Value = DisplayStatus(status);
            e.FormattingApplied = true;
            status = (status ?? "").ToUpperInvariant();
            e.CellStyle.ForeColor = status == "ACTIVE" ? Color.FromArgb(30, 110, 78) :
                status == "PENDING_APPROVAL" ? Color.FromArgb(143, 91, 24) :
                status == "REJECTED" ? Color.FromArgb(164, 63, 70) :
                Color.FromArgb(103, 118, 130);
            e.CellStyle.Font = StatusFont;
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
            cbStatus.SelectedItem = DisplayStatus(user.status);
            lblPageDescription.Text = (user.status ?? "").ToUpperInvariant() == "PENDING_APPROVAL"
                ? "Review this registration, then approve or reject it."
                : IsLastActiveAdministrator(user)
                ? "At least one active administrator must remain."
                : "Review registrations and manage administrator access.";
            UpdateControlStates();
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
                status = creating ? "ACTIVE" : _usersById[_selectedUserId.Value].status,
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
            lblPageDescription.Text = "Review registrations and manage administrator access.";
            txtUsername.Clear();
            txtFullname.Clear();
            txtPassword.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            txtContactNumber.Clear();
            if (cbRole.Items.Count > 0) cbRole.SelectedIndex = 0;
            if (_formMode == UserFormMode.View) cbStatus.SelectedIndex = -1;
            else cbStatus.SelectedItem = "Active";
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
            btnAdd.Visible = !editing;
            btnAdd.Enabled = !busy && !editing;
            User selected = null;
            if (_selectedUserId.HasValue) _usersById.TryGetValue(_selectedUserId.Value, out selected);
            string status = selected == null ? "" : (selected.status ?? "").ToUpperInvariant();
            btnEdit.Enabled = !busy && !editing && selected != null &&
                (status == "ACTIVE" || status == "INACTIVE");
            btnEdit.Visible = !editing && selected != null &&
                (status == "ACTIVE" || status == "INACTIVE");
            btnApprove.Visible = btnReject.Visible = status == "PENDING_APPROVAL" && !editing;
            btnActivate.Visible = status == "INACTIVE" && !editing;
            btnDeactivate.Visible = status == "ACTIVE" && !editing &&
                !IsLastActiveAdministrator(selected);
            btnApprove.Enabled = btnReject.Enabled = btnActivate.Enabled = btnDeactivate.Enabled = !busy;
            btnDelete.Visible = selected != null && status != "ARCHIVED" && !editing &&
                !IsLastActiveAdministrator(selected);
            btnDelete.Enabled = !busy && btnDelete.Visible;
            btnSave.Visible = btnCancel.Visible = editing;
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
            cbStatus.Enabled = false;
            txtFullname.Enabled = false;
        }

        private bool IsLastActiveAdministrator(User user)
        {
            if (user == null || (user.status ?? "").ToUpperInvariant() != "ACTIVE")
                return false;
            var row = _allRows.FirstOrDefault(item => item.UserId == user.user_id);
            if (row == null || !string.Equals(row.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
                return false;
            return _allRows.Count(item =>
                string.Equals(item.Role, "ADMIN", StringComparison.OrdinalIgnoreCase) &&
                (item.Status ?? "").ToUpperInvariant() == "ACTIVE") <= 1;
        }

        private static void ShowApiError(Exception exception)
        {
            var apiException = exception as ApiException;
            var message = apiException == null ? exception.Message : apiException.GetDisplayMessage();
            MessageBox.Show(message, "User Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void ApproveButton_Click(object sender, EventArgs e)
        {
            await PerformAccountActionAsync("approve", "Approve this registration and grant administrator access?");
        }

        private async void RejectButton_Click(object sender, EventArgs e)
        {
            await PerformAccountActionAsync("reject", "Reject this registration request?");
        }

        private async void ActivateButton_Click(object sender, EventArgs e)
        {
            await PerformAccountActionAsync("activate", "Activate this administrator account?");
        }

        private async void DeactivateButton_Click(object sender, EventArgs e)
        {
            await PerformAccountActionAsync("deactivate", "Deactivate this administrator account and end its sessions?");
        }

        private async void DeleteButton_Click(object sender, EventArgs e)
        {
            if (_isBusy || _isSaving || _formMode != UserFormMode.View || !_selectedUserId.HasValue)
                return;
            int userId = _selectedUserId.Value;
            User selected;
            if (!_usersById.TryGetValue(userId, out selected)) return;
            if (MessageBox.Show(this,
                "Delete this account? Access will end immediately. Historical records will be retained.\n\n" +
                selected.username,
                "Confirm user deletion", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes) return;
            SetBusy(true);
            try
            {
                await _service.DeleteUserAsync(userId, null);
                _selectedUserId = null;
                bool refreshed = await RefreshUsersAsync(showErrors: false);
                MessageBox.Show(this, refreshed ? "User account deleted." :
                    "The account was deleted, but the list could not be refreshed. Reopen this page to check its status.",
                    "User Management", MessageBoxButtons.OK,
                    refreshed ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (AuthenticationSessionEndedException) { }
            catch (Exception error)
            {
                await RefreshUsersAsync(showErrors: false);
                ShowApiError(error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task PerformAccountActionAsync(string action, string question)
        {
            if (_isBusy || _isSaving || _formMode != UserFormMode.View || !_selectedUserId.HasValue)
                return;
            int userId = _selectedUserId.Value;
            User selected;
            if (!_usersById.TryGetValue(userId, out selected)) return;
            if (MessageBox.Show(this, question + "\n\n" + selected.username,
                "Confirm account action", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;
            SetBusy(true);
            try
            {
                await _service.ChangeAccountStatusAsync(userId, action);
                bool refreshed = await RefreshUsersAsync(showErrors: false);
                MessageBox.Show(this, refreshed ? "Account " + action + "d." :
                    "The account was changed, but the list could not be refreshed. Reopen this page to check its status.",
                    "User Management", MessageBoxButtons.OK,
                    refreshed ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (AuthenticationSessionEndedException) { }
            catch (Exception error)
            {
                await RefreshUsersAsync(showErrors: false);
                ShowApiError(error);
            }
            finally
            {
                SetBusy(false);
            }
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
            SetFormMode(UserFormMode.Add);
            ClearEditorFields();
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
