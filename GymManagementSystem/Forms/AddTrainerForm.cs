using System;
using System.Drawing;
using System.Windows.Forms;
using GymManagementSystem.BL;
using GymManagementSystem.Models;
using GymManagementSystem.Interfaces;

namespace GymManagementSystem.Forms
{
    public partial class AddTrainerForm : BaseForm, IFormActions  
    {
        private TextBox txtName;
        private TextBox txtCNIC;
        private ComboBox cmbGender;
        private DateTimePicker dtDOB;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private DateTimePicker dtJoinDate;
        private TextBox txtSpecialization;
        private TextBox txtSalary;
        private Panel centerPanel;
        private Button btnAddTrainer;
        private Button btnBack;
        private Label lblHeading;

        public AddTrainerForm()
        {
            InitializeComponent();
            this.Load += AddTrainerForm_Load;
        }

        private void AddTrainerForm_Load(object sender, EventArgs e)
        {
            SetFormProperties();  
            InitializeUI();       
        }

        
        protected override void InitializeUI()
        {
            CreateCenterPanel();
            CreateHeading();
            CreateNameControls();
            CreateCNICControls();
            CreateGenderControls();
            CreateDOBControls();
            CreatePhoneControls();
            CreateEmailControls();
            CreateAddressControls();
            CreateSpecializationControls();
            CreateSalaryControls();
            CreateJoinDateControls();
            CreateAddTrainerButton();
            CreateBackButton();
        }

       
        public bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCNIC.Text))
            {
                MessageBox.Show("Please fill required fields");
                return false;
            }

            if (!decimal.TryParse(txtSalary.Text.Trim(), out _))
            {
                MessageBox.Show("Please enter a valid salary amount");
                return false;
            }

            return true;
        }

        
        public void ClearFields()
        {
            txtName.Clear();
            txtCNIC.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtSpecialization.Clear();
            txtSalary.Clear();

            cmbGender.SelectedIndex = -1;

            dtDOB.Value = DateTime.Now;
            dtJoinDate.Value = DateTime.Now;

            txtName.Focus();
        }

        
        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnAddTrainer_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;  

            try
            {
                Trainer t = new Trainer();

                t.FullName = txtName.Text.Trim();
                t.CNIC = txtCNIC.Text.Trim();
                t.Gender = cmbGender.Text;
                t.DOB = dtDOB.Value.Date;
                t.Phone = txtPhone.Text.Trim();
                t.Email = txtEmail.Text.Trim();
                t.Address = txtAddress.Text.Trim();
                t.Specialization = txtSpecialization.Text.Trim();
                t.Salary = decimal.Parse(txtSalary.Text.Trim());
                t.JoinDate = dtJoinDate.Value.Date;

                TrainerBL.AddTrainer(t);

                MessageBox.Show(
                    "Trainer added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();  
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

      
        private void CreateCenterPanel()
        {
            centerPanel = new Panel();
            centerPanel.Size = new Size(900, 650);
            centerPanel.BackColor = Color.White;
            centerPanel.Location = new Point(
                (this.ClientSize.Width - centerPanel.Width) / 2, 10);
            centerPanel.Anchor = AnchorStyles.Top;
            this.Controls.Add(centerPanel);
            centerPanel.BringToFront();
        }

        private void CreateHeading()
        {
            lblHeading = new Label();
            lblHeading.Text = "ADD TRAINER";
            lblHeading.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeading.ForeColor = Color.DarkBlue;
            lblHeading.AutoSize = true;
            lblHeading.Location = new Point(25, 20);
            centerPanel.Controls.Add(lblHeading);
        }

        private void CreateNameControls()
        {
            Label lblName = new Label();
            lblName.Text = "Full Name";
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblName.Location = new Point(80, 90);

            txtName = new TextBox();
            txtName.Location = new Point(80, 115);
            txtName.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblName);
            centerPanel.Controls.Add(txtName);
        }

        private void CreateCNICControls()
        {
            Label lblCNIC = new Label();
            lblCNIC.Text = "CNIC";
            lblCNIC.AutoSize = true;
            lblCNIC.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblCNIC.Location = new Point(80, 170);

            txtCNIC = new TextBox();
            txtCNIC.Location = new Point(80, 195);
            txtCNIC.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblCNIC);
            centerPanel.Controls.Add(txtCNIC);
        }

        private void CreateGenderControls()
        {
            Label lblGender = new Label();
            lblGender.Text = "Gender";
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblGender.Location = new Point(80, 250);

            cmbGender = new ComboBox();
            cmbGender.Location = new Point(80, 275);
            cmbGender.Size = new Size(300, 35);
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");

            centerPanel.Controls.Add(lblGender);
            centerPanel.Controls.Add(cmbGender);
        }

        private void CreateDOBControls()
        {
            Label lblDOB = new Label();
            lblDOB.Text = "Date Of Birth";
            lblDOB.AutoSize = true;
            lblDOB.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblDOB.Location = new Point(80, 330);

            dtDOB = new DateTimePicker();
            dtDOB.Location = new Point(80, 355);
            dtDOB.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblDOB);
            centerPanel.Controls.Add(dtDOB);
        }

        private void CreatePhoneControls()
        {
            Label lblPhone = new Label();
            lblPhone.Text = "Phone";
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblPhone.Location = new Point(500, 90);

            txtPhone = new TextBox();
            txtPhone.Location = new Point(500, 115);
            txtPhone.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblPhone);
            centerPanel.Controls.Add(txtPhone);
        }

        private void CreateEmailControls()
        {
            Label lblEmail = new Label();
            lblEmail.Text = "Email";
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblEmail.Location = new Point(500, 170);

            txtEmail = new TextBox();
            txtEmail.Location = new Point(500, 195);
            txtEmail.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblEmail);
            centerPanel.Controls.Add(txtEmail);
        }

        private void CreateAddressControls()
        {
            Label lblAddress = new Label();
            lblAddress.Text = "Address";
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblAddress.Location = new Point(500, 250);

            txtAddress = new TextBox();
            txtAddress.Location = new Point(500, 275);
            txtAddress.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblAddress);
            centerPanel.Controls.Add(txtAddress);
        }

        private void CreateSpecializationControls()
        {
            Label lblSpecialization = new Label();
            lblSpecialization.Text = "Specialization";
            lblSpecialization.AutoSize = true;
            lblSpecialization.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblSpecialization.Location = new Point(500, 330);

            txtSpecialization = new TextBox();
            txtSpecialization.Location = new Point(500, 355);
            txtSpecialization.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblSpecialization);
            centerPanel.Controls.Add(txtSpecialization);
        }

        private void CreateSalaryControls()
        {
            Label lblSalary = new Label();
            lblSalary.Text = "Salary";
            lblSalary.AutoSize = true;
            lblSalary.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblSalary.Location = new Point(500, 410);

            txtSalary = new TextBox();
            txtSalary.Location = new Point(500, 435);
            txtSalary.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblSalary);
            centerPanel.Controls.Add(txtSalary);
        }

        private void CreateJoinDateControls()
        {
            Label lblJoinDate = new Label();
            lblJoinDate.Text = "Join Date";
            lblJoinDate.AutoSize = true;
            lblJoinDate.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblJoinDate.Location = new Point(80, 410);

            dtJoinDate = new DateTimePicker();
            dtJoinDate.Location = new Point(80, 435);
            dtJoinDate.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblJoinDate);
            centerPanel.Controls.Add(dtJoinDate);
        }

        private void CreateAddTrainerButton()
        {
            btnAddTrainer = new Button();
            btnAddTrainer.Text = "ADD TRAINER";
            btnAddTrainer.Size = new Size(220, 50);
            btnAddTrainer.Location = new Point(340, 520);
            btnAddTrainer.BackColor = Color.FromArgb(30, 58, 138);
            btnAddTrainer.ForeColor = Color.White;
            btnAddTrainer.FlatStyle = FlatStyle.Flat;
            btnAddTrainer.FlatAppearance.BorderSize = 0;
            btnAddTrainer.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnAddTrainer.Click += BtnAddTrainer_Click;
            centerPanel.Controls.Add(btnAddTrainer);
        }

        private void CreateBackButton()
        {
            btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Size = new Size(220, 50);
            btnBack.Location = new Point(340, 585);
            btnBack.BackColor = Color.FromArgb(30, 58, 138);
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnBack.Click += BtnBack_Click;
            centerPanel.Controls.Add(btnBack);
        }
    }
}