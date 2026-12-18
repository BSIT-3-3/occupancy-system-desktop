using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Reflection;
using System.Windows.Forms;
using Krypton.Toolkit;
using OccupancyMonitor.Forms;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;

internal static class UserManagementGridSmoke
{
    private static object Field(object instance, string name)
    {
        return instance.GetType().GetField(name,
            BindingFlags.Instance | BindingFlags.NonPublic).GetValue(instance);
    }

    private static void SetField(object instance, string name, object value)
    {
        instance.GetType().GetField(name,
            BindingFlags.Instance | BindingFlags.NonPublic).SetValue(instance, value);
    }

    private static void ApplyFilters(ucUserProfile control)
    {
        control.GetType().GetMethod("ApplyFilters",
            BindingFlags.Instance | BindingFlags.NonPublic).Invoke(control,
                new object[] { false, null });
    }

    private static void ClickAction(ucUserProfile control, string method)
    {
        control.GetType().GetMethod(method,
            BindingFlags.Instance | BindingFlags.NonPublic).Invoke(control,
                new object[] { null, EventArgs.Empty });
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    [STAThread]
    private static void Main()
    {
        using (var http = new HttpClient())
        using (var control = new ucUserProfile(new UserService(new ApiClient(http))))
        {
            var users = (Dictionary<int, User>)Field(control, "_usersById");
            users[1] = new User { user_id = 1, username = "first", status = "ACTIVE", role_id = 1 };
            users[2] = new User { user_id = 2, username = "second", status = "ACTIVE", role_id = 1 };
            var rows = new List<UserManagementRow> {
                new UserManagementRow { UserId = 1, Username = "first", Status = "ACTIVE", Role = "ADMIN" },
                new UserManagementRow { UserId = 2, Username = "second", Status = "ACTIVE", Role = "ADMIN" }
            };
            SetField(control, "_allRows", rows);
            SetField(control, "_selectedUserId", (int?)2);
            ApplyFilters(control);
            var grid = (DataGridView)Field(control, "dgvUserManagement");
            Check(grid.CurrentCell != null && grid.CurrentCell.OwningColumn.Visible,
                "Selected current cell must be visible after refresh.");
            Check(grid.SelectedRows.Count == 1 &&
                  ((UserManagementRow)grid.SelectedRows[0].DataBoundItem).UserId == 2,
                "Previous user selection was not restored.");
            Check(((Button)Field(control, "btnDeactivate")).Visible &&
                  !((Button)Field(control, "btnActivate")).Visible &&
                  ((Button)Field(control, "btnDelete")).Visible,
                "Active account actions do not match the selected user.");

            users[2].status = "INACTIVE";
            rows[1].Status = "INACTIVE";
            var filter = (KryptonComboBox)Field(control, "kryptonComboBox1");
            filter.Items.AddRange(new object[] { "All statuses", "Active", "Rejected" });
            filter.SelectedItem = "Active";
            Check(grid.CurrentCell != null && grid.CurrentCell.OwningColumn.Visible &&
                  grid.SelectedRows.Count == 1 &&
                  ((UserManagementRow)grid.SelectedRows[0].DataBoundItem).UserId == 1,
                "Filter did not select a visible remaining user.");
            Check((int?)Field(control, "_selectedUserId") == 1,
                "Account details did not follow the visible row.");
            Check(!((Button)Field(control, "btnDeactivate")).Visible,
                "The only remaining active administrator must not be deactivatable.");
            Check(!((Button)Field(control, "btnDelete")).Visible,
                "The only remaining active administrator must not be deletable.");

            filter.SelectedItem = "Rejected";
            Check(grid.Rows.Count == 0 && grid.CurrentCell == null &&
                  !((int?)Field(control, "_selectedUserId")).HasValue &&
                  ((KryptonComboBox)Field(control, "cbStatus")).SelectedIndex == -1,
                "Empty filter did not clear selection and details.");
            Check(!((Button)Field(control, "btnActivate")).Visible &&
                  !((Button)Field(control, "btnDeactivate")).Visible &&
                  !((Button)Field(control, "btnEdit")).Visible &&
                  !((Button)Field(control, "btnDelete")).Visible,
                "Account actions remained visible without a selected user.");

            filter.SelectedItem = "All statuses";
            SetField(control, "_selectedUserId", (int?)2);
            ApplyFilters(control);
            var status = (KryptonComboBox)Field(control, "cbStatus");
            Check(grid.SelectedRows.Count == 1 &&
                  ((UserManagementRow)grid.SelectedRows[0].DataBoundItem).UserId == 2 &&
                  (string)status.SelectedItem == "Inactive",
                "Updated account status did not reach the grid and details.");
            Check((string)grid.SelectedRows[0].Cells["Status"].FormattedValue
                  == "Inactive" &&
                  ((Button)Field(control, "btnActivate")).Visible &&
                  !((Button)Field(control, "btnDeactivate")).Visible,
                "Inactive status or account actions do not match backend data.");

            users[3] = new User { user_id = 3, username = "added", status = "ACTIVE", role_id = 1 };
            rows.Add(new UserManagementRow { UserId = 3, Username = "added", Status = "ACTIVE", Role = "ADMIN" });
            SetField(control, "_selectedUserId", (int?)3);
            ApplyFilters(control);
            var editorUsername = (KryptonTextBox)Field(control, "txtUsername");
            Check(grid.SelectedRows.Count == 1 && editorUsername.Text == "added",
                "New account was not selected after refresh.");

            users[3].username = "edited";
            rows[2].Username = "edited";
            ApplyFilters(control);
            Check(grid.SelectedRows.Count == 1 && editorUsername.Text == "edited",
                "Edited account details did not refresh.");

            ClickAction(control, "AddButton_Click");
            Check(control.HasOpenEditor && (string)status.SelectedItem == "Active" &&
                  !((int?)Field(control, "_selectedUserId")).HasValue,
                "Add mode did not initialize a clear active account editor.");
            ClickAction(control, "CancelButton_Click");
            Check(!control.HasOpenEditor && grid.CurrentCell != null &&
                  grid.CurrentCell.OwningColumn.Visible,
                "Cancelling Add did not restore a valid grid selection.");
            ClickAction(control, "EditButton_Click");
            Check(control.HasOpenEditor && editorUsername.Text == "edited",
                "Edit mode did not preserve the selected account details.");
            ClickAction(control, "CancelButton_Click");
            users.Remove(3);
            rows.RemoveAt(2);
            SetField(control, "_selectedUserId", (int?)null);
            ApplyFilters(control);
            Check(grid.SelectedRows.Count == 1 && grid.CurrentCell != null &&
                  grid.CurrentCell.OwningColumn.Visible &&
                  editorUsername.Text != "edited",
                "Deleting the selected user did not restore a valid remaining selection.");
        }
        Console.WriteLine("User grid refresh, status filtering, add/edit selection, and empty-result checks passed.");
    }
}
