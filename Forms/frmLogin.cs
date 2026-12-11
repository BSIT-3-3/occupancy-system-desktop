using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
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
        }

        public frmLogin(ApiClient apiClient) : this()
        {
            _apiClient = apiClient;
            _loginService = new LoginService(apiClient);

            txtPass.UseSystemPasswordChar = true;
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
                        Show();
                    }
                };
                txtPass.Clear();
                this.Hide();
                mainForm.Show();
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.GetDisplayMessage());
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(ex.Message);
            }

            catch (Exception ex)
            {
                MessageBox.Show(
                ex.ToString(),
                "Login Debug Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
                );
            }
            finally
            {
                if (realtimeService != null) realtimeService.Dispose();
                if (session != null) session.Dispose();
                _authenticating = false;
                btnLogin.Enabled = true;
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtUsername_Click(object sender, EventArgs e)
        {

        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (txtPass.UseSystemPasswordChar)
            {
                txtPass.UseSystemPasswordChar = false;
                txtPass.PasswordChar = '\0';
            }
            else
            {
                txtPass.UseSystemPasswordChar = true;
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
