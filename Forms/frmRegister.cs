using System;
using System.Drawing;
using System.Net.Http;
using System.Windows.Forms;
using Krypton.Toolkit;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;

namespace OccupancyMonitor.Forms
{
    public partial class frmRegister : Form
    {
        private readonly LoginService _loginService;
        private bool _submitting;

        public frmRegister()
        {
            InitializeComponent();
            AcceptButton = btnRegister;
            ActiveControl = txtFirstName;
        }

        public frmRegister(ApiClient apiClient) : this()
        {
            _loginService = new LoginService(apiClient);
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            if (_submitting) return;
            if (_loginService == null)
            {
                ShowFeedback("Registration is unavailable. Please reopen the sign-in window.");
                return;
            }

            RegistrationRequest request = ValidateRequest();
            if (request == null) return;

            SetSubmitting(true);
            try
            {
                await _loginService.RegisterAsync(request);
                txtPassword.Clear();
                txtConfirmPassword.Clear();
                SetSubmitting(false);
                MessageBox.Show(this,
                    "Registration submitted. An administrator must approve your account before you can sign in.",
                    "Registration submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ApiException error)
            {
                ShowFeedback(error.GetDisplayMessage());
            }
            catch (HttpRequestException)
            {
                ShowFeedback("Registration could not be confirmed. Check with an administrator before retrying.");
            }
            catch (Exception)
            {
                ShowFeedback("Registration could not be completed. Please try again.");
            }
            finally
            {
                if (!IsDisposed) SetSubmitting(false);
            }
        }

        private RegistrationRequest ValidateRequest()
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string middleName = txtMiddleName.Text.Trim();
            string contact = txtContact.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (firstName.Length == 0) return Invalid("Enter your first name.", txtFirstName);
            if (lastName.Length == 0) return Invalid("Enter your last name.", txtLastName);
            if (username.Length == 0) return Invalid("Enter a username.", txtUsername);
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return Invalid("Use a password with at least 8 characters.", txtPassword);
            if (password != txtConfirmPassword.Text)
                return Invalid("Passwords do not match.", txtConfirmPassword);

            return new RegistrationRequest
            {
                first_name = firstName,
                middle_name = middleName.Length == 0 ? null : middleName,
                last_name = lastName,
                contact_number = contact.Length == 0 ? null : contact,
                username = username,
                password = password,
                confirm_password = txtConfirmPassword.Text
            };
        }

        private RegistrationRequest Invalid(string message, KryptonTextBox field)
        {
            ShowFeedback(message);
            field.Focus();
            return null;
        }

        private void ShowFeedback(string message)
        {
            feedbackLabel.ForeColor = Color.FromArgb(164, 63, 70);
            feedbackLabel.Text = message;
        }

        private void SetSubmitting(bool submitting)
        {
            _submitting = submitting;
            formPanel.Enabled = !submitting;
            UseWaitCursor = submitting;
            btnRegister.Text = submitting ? "Submitting..." : "Register";
            if (submitting)
            {
                feedbackLabel.ForeColor = Color.FromArgb(45, 96, 126);
                feedbackLabel.Text = "Submitting your registration...";
            }
        }

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            TogglePassword(txtPassword, btnShowPassword, "password");
        }

        private void btnShowConfirm_Click(object sender, EventArgs e)
        {
            TogglePassword(txtConfirmPassword, btnShowConfirm, "confirmation password");
        }

        private static void TogglePassword(KryptonTextBox field, Button button, string name)
        {
            field.UseSystemPasswordChar = !field.UseSystemPasswordChar;
            button.Text = field.UseSystemPasswordChar ? "Show" : "Hide";
            button.AccessibleName = (field.UseSystemPasswordChar ? "Show " : "Hide ") + name;
            field.Focus();
        }

        private void loginLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Close();
        }

        private void frmRegister_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_submitting) e.Cancel = true;
        }
    }
}
