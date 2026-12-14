using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using OccupancyMonitor;
using OccupancyMonitor.Services;
using OccupancyMonitor.Services.Realtime;
using OccupancyMonitor.Models;
using System.Net.Http;
namespace WindowsFormsApp1
{
    public partial class frmLogin : Form
    {
        private readonly LoginService _loginService;
        private readonly ApiClient _apiClient;
        private bool _authenticating;

        public frmLogin()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;
            this.ActiveControl = txtUser;
            ResetPasswordVisibility();
        }

        public frmLogin(ApiClient apiClient) : this()
        {
            _apiClient = apiClient;
            _loginService = new LoginService(apiClient);

        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (_authenticating || _loginService == null) return;
            _authenticating = true;
            btnLogin.Enabled = false;
            var request = new LoginRequest()
            {
                username = txtUser.Text,
                password = txtPass.Text
            };

            AuthenticationSession session = null;
            IRealtimeService realtimeService = null;
            try
            {
                var result = await _loginService.LoginAsync(request);
                session = new AuthenticationSession(_loginService, result);
                var authenticatedClient = _apiClient.CreateForSession(session);
                realtimeService = new SocketIoRealtimeService(_apiClient.BaseAddress, session);
                var mainForm = new MainForm(session, _loginService, authenticatedClient,
                    result.User, realtimeService);
                session = null;
                realtimeService = null;
                mainForm.FormClosed += (closedForm, args) =>
                {
                    if (!IsDisposed)
                    {
                        txtPass.Clear();
                        ResetPasswordVisibility();
                        Show();
                    }
                };
                txtPass.Clear();
                ResetPasswordVisibility();
                this.Hide();
                mainForm.Show();
            }
            catch (ApiException ex)
            {
                MessageBox.Show(this, ex.GetDisplayMessage(), "Sign in",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(this, ex.Message, "Sign in",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            catch (Exception)
            {
                MessageBox.Show(this, "Sign in could not be completed. Please try again.",
                    "Sign in", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (realtimeService != null) realtimeService.Dispose();
                if (session != null) session.Dispose();
                _authenticating = false;
                btnLogin.Enabled = true;
            }

        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !txtPass.UseSystemPasswordChar;
            btnShow.Text = txtPass.UseSystemPasswordChar ? "Show" : "Hide";
            btnShow.AccessibleName = txtPass.UseSystemPasswordChar
                ? "Show password" : "Hide password";
            txtPass.Focus();
        }

        private void ResetPasswordVisibility()
        {
            txtPass.UseSystemPasswordChar = true;
            btnShow.Text = "Show";
            btnShow.AccessibleName = "Show password";
        }

        private void registerLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_apiClient == null) return;
            using (var registration = new OccupancyMonitor.Forms.frmRegister(_apiClient))
            {
                registration.ShowDialog(this);
            }
        }
    }
}
