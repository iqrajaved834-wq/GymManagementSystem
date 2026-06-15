using GymManagementSystem.BL;
using GymManagementSystem.Interfaces;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public partial class LoginForm : BaseForm, IFormActions
    {
        PictureBox? picLogo;
        Label? lblGymName, lblUsername, lblPassword, lblRole;
        TextBox? txtUsername, txtPassword;
        ComboBox? cmbRole;
        CheckBox? chkShowPassword;
        Button? btnLogin;

        public LoginForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            SetFormProperties();
            InitializeUI();
            this.Resize += (s, e2) => CenterControls();
        }

        protected override void InitializeUI()
        {
            CreateLogo();
            CreateGymLabel();
            CreateUsernameControls();
            CreatePasswordControls();
            CreateRoleControls();
            CreateLoginButton();
            CenterControls();
            cmbRole!.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public bool ValidateInputs()
        {
            string username = txtUsername!.Text.Trim();
            string password = txtPassword!.Text.Trim();
            string role = cmbRole!.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter a username.");
                txtUsername.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter a password.");
                txtPassword.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show("Please select a role.");
                cmbRole.Focus();
                return false;
            }
            return true;
        }

        public void ClearFields()
        {
            txtUsername!.Clear();
            txtPassword!.Clear();
            cmbRole!.SelectedIndex = -1;
            txtUsername.Focus();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string username = txtUsername!.Text.Trim();
            string password = txtPassword!.Text.Trim();
            string role = cmbRole!.Text.Trim();

            bool isValidUser = UserBL.Login(username, password, role);

            if (isValidUser)
            {
                MessageBox.Show("Login Successful!");
                DashboardForm dashboard = new DashboardForm(username, role);
                dashboard.Show();
                this.Hide();
                dashboard.FormClosed += (s, args) => this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Invalid Username, Password or Role!",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                ClearFields();
            }
        }

        private void CenterControls()
        {
            if (picLogo == null || lblGymName == null || lblUsername == null ||
                txtUsername == null || lblPassword == null || txtPassword == null ||
                chkShowPassword == null || lblRole == null || cmbRole == null ||
                btnLogin == null)
                return;

            Center(picLogo, 20);
            Center(lblGymName, 180);
            Center(lblUsername, 280);
            Center(txtUsername, 320);
            Center(lblPassword, 380);
            Center(txtPassword, 420);
            Center(chkShowPassword, 470);
            Center(lblRole, 510);
            Center(cmbRole, 550);
            Center(btnLogin, 640);
        }

        private void Center(Control ctrl, int y)
        {
            ctrl.Location = new Point(
                (this.ClientSize.Width - ctrl.Width) / 2, y);
        }

        private void CreateGymLabel()
        {
            Color darkBlue = Color.FromArgb(10, 25, 74);
            lblGymName = new Label();
            lblGymName.Text = "POWER FITNESS GYM";
            lblGymName.Font = new Font("Arial", 28, FontStyle.Bold);
            lblGymName.ForeColor = Color.White;
            lblGymName.BackColor = darkBlue;
            lblGymName.AutoSize = false;
            lblGymName.TextAlign = ContentAlignment.MiddleCenter;
            lblGymName.Size = new Size(500, 70);
            Controls.Add(lblGymName);
        }

        private void CreateLogo()
        {
            picLogo = new PictureBox();
            picLogo.Image = Properties.Resources.logo_removebg_preview;
            picLogo.Size = new Size(150, 150);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = Color.Transparent;
            Controls.Add(picLogo);
        }

        private void CreateUsernameControls()
        {
            Color darkBlue = Color.FromArgb(10, 25, 74);

            lblUsername = new Label();
            lblUsername.Text = "Username";
            lblUsername.Font = new Font("Arial", 13, FontStyle.Bold);
            lblUsername.ForeColor = Color.White;
            lblUsername.BackColor = darkBlue;
            lblUsername.AutoSize = false;
            lblUsername.TextAlign = ContentAlignment.MiddleCenter;
            lblUsername.Size = new Size(300, 35);
            Controls.Add(lblUsername);

            txtUsername = new TextBox();
            txtUsername.Size = new Size(300, 40);
            txtUsername.Font = new Font("Arial", 13);
            txtUsername.BackColor = darkBlue;
            txtUsername.ForeColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(txtUsername);
        }

        private void CreatePasswordControls()
        {
            Color darkBlue = Color.FromArgb(10, 25, 74);

            lblPassword = new Label();
            lblPassword.Text = "Password";
            lblPassword.Font = new Font("Arial", 13, FontStyle.Bold);
            lblPassword.ForeColor = Color.White;
            lblPassword.BackColor = darkBlue;
            lblPassword.AutoSize = false;
            lblPassword.TextAlign = ContentAlignment.MiddleCenter;
            lblPassword.Size = new Size(300, 35);
            Controls.Add(lblPassword);

            txtPassword = new TextBox();
            txtPassword.Size = new Size(300, 40);
            txtPassword.Font = new Font("Arial", 13);
            txtPassword.BackColor = darkBlue;
            txtPassword.ForeColor = Color.White;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(txtPassword);

            chkShowPassword = new CheckBox();
            chkShowPassword.Text = "Show Password";
            chkShowPassword.ForeColor = Color.White;
            chkShowPassword.BackColor = darkBlue;
            chkShowPassword.Font = new Font("Arial", 11, FontStyle.Bold);
            chkShowPassword.AutoSize = true;
            chkShowPassword.CheckedChanged += (s, e) =>
            {
                txtPassword!.UseSystemPasswordChar = !chkShowPassword.Checked;
            };
            Controls.Add(chkShowPassword);
        }

        private void CreateRoleControls()
        {
            Color darkBlue = Color.FromArgb(10, 25, 74);

            lblRole = new Label();
            lblRole.Text = "Select Role";
            lblRole.Font = new Font("Arial", 13, FontStyle.Bold);
            lblRole.ForeColor = Color.White;
            lblRole.BackColor = darkBlue;
            lblRole.AutoSize = false;
            lblRole.TextAlign = ContentAlignment.MiddleCenter;
            lblRole.Size = new Size(300, 35);
            Controls.Add(lblRole);

            cmbRole = new ComboBox();
            cmbRole.Size = new Size(300, 40);
            cmbRole.Font = new Font("Arial", 13);
            cmbRole.BackColor = darkBlue;
            cmbRole.ForeColor = Color.White;
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Receptionist");
            cmbRole.Items.Add("Trainer");
            Controls.Add(cmbRole);
        }

        private void CreateLoginButton()
        {
            Color darkBlue = Color.FromArgb(10, 25, 74);

            btnLogin = new Button();
            btnLogin.Text = "LOGIN";
            btnLogin.Size = new Size(250, 60);
            btnLogin.BackColor = darkBlue;
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Arial", 16, FontStyle.Bold);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            Controls.Add(btnLogin);
        }
    }
}