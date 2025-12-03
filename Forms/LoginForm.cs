using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartHomeScada.Forms
{
    public class LoginForm : Form
    {
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUserLabel;
        private Label lblPassLabel;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblDemoCreds;
        private Label lblMessage;

        private const string DemoUsername = "admin";
        private const string DemoPassword = "password123";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "SmartHome SCADA - Login";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(500, 400);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(25, 25, 40);
            ForeColor = Color.White;

            lblTitle = new Label
            {
                Text = "SmartHome SCADA",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(120, 30)
            };

            lblSubtitle = new Label
            {
                Text = "Demo Login",
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(200, 70)
            };

            lblUserLabel = new Label
            {
                Text = "Username:",
                AutoSize = true,
                Location = new Point(80, 130)
            };

            lblPassLabel = new Label
            {
                Text = "Password:",
                AutoSize = true,
                Location = new Point(80, 170)
            };

            txtUsername = new TextBox
            {
                Location = new Point(170, 125),
                Width = 220
            };

            txtPassword = new TextBox
            {
                Location = new Point(170, 165),
                Width = 220,
                UseSystemPasswordChar = true
            };

            btnLogin = new Button
            {
                Text = "Login",
                Location = new Point(170, 220),
                Size = new Size(220, 35),
                BackColor = Color.FromArgb(0, 122, 204),
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            lblDemoCreds = new Label
            {
                Text = $"Demo credentials →  {DemoUsername}  /  {DemoPassword}",
                AutoSize = true,
                Location = new Point(80, 280),
                ForeColor = Color.LightGreen
            };

            lblMessage = new Label
            {
                AutoSize = true,
                Location = new Point(80, 310),
                ForeColor = Color.OrangeRed
            };

            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblUserLabel);
            Controls.Add(lblPassLabel);
            Controls.Add(txtUsername);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(lblDemoCreds);
            Controls.Add(lblMessage);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (txtUsername.Text == DemoUsername && txtPassword.Text == DemoPassword)
            {
                lblMessage.Text = string.Empty;
                var dashboard = new DashboardForm();
                dashboard.FormClosed += (s, args) => this.Close();
                dashboard.Show();
                Hide();
            }
            else
            {
                lblMessage.Text = "Invalid username or password. Please try again.";
            }
        }
    }
}
