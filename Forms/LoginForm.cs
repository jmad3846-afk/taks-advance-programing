using System;
using System.Drawing;
using System.Windows.Forms;
using wherer_house_managment_system.Services;

namespace wherer_house_managment_system.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUser, txtPass;
        private AuthService _auth = new AuthService();

        public LoginForm()
        {
            this.Text = "Login";
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeUI();
        }

        private void InitializeUI()
        {
            txtUser = new TextBox { Dock = DockStyle.Top, Margin = new Padding(10) };
            txtPass = new TextBox { Dock = DockStyle.Top, PasswordChar = '*', Margin = new Padding(10) };

            Button btnLogin = new Button { Text = "Login", Dock = DockStyle.Top, Height = 40 };
            btnLogin.Click += BtnLogin_Click;

            Button btnGoToRegister = new Button { Text = "Register New Account", Dock = DockStyle.Top };
            btnGoToRegister.Click += (s, e) => { new RegisterForm().Show(); this.Hide(); };

            this.Controls.AddRange(new Control[] { btnGoToRegister, btnLogin, txtPass, new Label { Text = "Password:", Dock = DockStyle.Top }, txtUser, new Label { Text = "Username:", Dock = DockStyle.Top } });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (_auth.Login(txtUser.Text, txtPass.Text))
            {
                MessageBox.Show("Welcome " + AuthService.CurrentUser.Username);
                new MainForm().Show();
                this.Hide();
            }
            else MessageBox.Show("Invalid Credentials!");
        }
    }
}