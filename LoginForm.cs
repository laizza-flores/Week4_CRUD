using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD
{
    public partial class LoginForm : Form
    {
        private readonly AuthRepository auth =
            new AuthRepository();

        public string SignedInUser { get; private set; } = "";

        public LoginForm()
        {
            InitializeComponent();

            btnLogin.Click -= btnLogin_Click;
            btnLogin.Click += btnLogin_Click;

            btnCreateAccount.Click -= btnCreateAccount_Click;
            btnCreateAccount.Click += btnCreateAccount_Click;

            Shown -= LoginForm_Shown;
            Shown += LoginForm_Shown;

            txtPassword.UseSystemPasswordChar = true;

            AcceptButton = btnLogin;
        }

        private void LoginForm_Shown(
            object? sender, EventArgs e)
        {
            CheckAccountSetup();
        }

        private void CheckAccountSetup()
        {
            try
            {
                bool hasUsers = auth.HasUsers();

                btnCreateAccount.Visible = !hasUsers;
                btnLogin.Enabled = hasUsers;

                lblLoginStatus.Text = hasUsers
                    ? ""
                    : "Create your initial account first.";
            }
            catch (SqlException)
            {
                btnLogin.Enabled = false;
                btnCreateAccount.Enabled = false;

                lblLoginStatus.Text =
                    "Database connection failed.";

                MessageBox.Show(
                    "Unable to connect to the database.");

                AppLogger.Log("ERROR",
                    "Account setup check failed.");
            }
        }

        private void btnCreateAccount_Click(
            object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                username.Length > 50 ||
                password.Length < 12 ||
                password.Length > 128)
            {
                MessageBox.Show(
                    "Enter a username and a password " +
                    "with 12 to 128 characters.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                if (auth.CreateInitialUser(username, password))
                {
                    AppLogger.Log("INFO",
                        $"Initial account created: {username}");

                    MessageBox.Show(
                        "Account created successfully. " +
                        "You may now sign in.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txtPassword.Clear();

                    CheckAccountSetup();

                    txtPassword.Focus();
                }
                else
                {
                    MessageBox.Show(
                        "Unable to create the initial account.");

                    CheckAccountSetup();
                }
            }
            catch (SqlException)
            {
                AppLogger.Log("ERROR",
                    $"Account creation failed: {username}");

                MessageBox.Show(
                    "Unable to create account. " +
                    "Please check the database.");
            }
        }

        private void btnLogin_Click(
            object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            try
            {
                if (string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrEmpty(password) ||
                    !auth.Login(username, password))
                {
                    AppLogger.Log("WARNING",
                        $"Failed login: {username}");

                    lblLoginStatus.Text =
                        "Invalid username or password.";

                    MessageBox.Show(
                        "Invalid username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtPassword.Clear();
                    txtPassword.Focus();

                    return;
                }

                SignedInUser = username;

                AppLogger.Log("INFO",
                    $"Successful login: {username}");

                DialogResult = DialogResult.OK;

                Close();
            }
            catch (SqlException)
            {
                AppLogger.Log("ERROR",
                    $"Login database error: {username}");

                MessageBox.Show(
                    "Unable to connect to the database.");
            }
        }
    }
}