using System;
using System.Drawing;
using System.Windows.Forms;
using GymManagementSystem.BL;
using GymManagementSystem.Models;
using GymManagementSystem.Interfaces;

namespace GymManagementSystem.Forms
{
    public partial class AddMemberForm : BaseForm, IFormActions  
    {
        private TextBox txtName;
        private TextBox txtCNIC;
        private ComboBox cmbGender;
        private DateTimePicker dtDOB;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private DateTimePicker dtJoinDate;
        private Panel centerPanel;
        private Button btnAddMember;
        private Button btnBack;
        private Label lblHeading;

        public AddMemberForm()
        {
            InitializeComponent();
            this.Load += AddMemberForm_Load;
        }

        private void AddMemberForm_Load(object sender, EventArgs e)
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
            CreateJoinDateControls();
            CreateAddMemberButton();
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
            return true;
        }

        
        public void ClearFields()
        {
            txtName.Clear();
            txtCNIC.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();

            cmbGender.SelectedIndex = -1;

            dtDOB.Value = DateTime.Now;
            dtJoinDate.Value = DateTime.Now;

            txtName.Focus();
        }

       
        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnAddMember_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;  

            try
            {
                Member member = new Member();

                member.FullName = txtName.Text.Trim();
                member.CNIC = txtCNIC.Text.Trim();
                member.Gender = cmbGender.Text;
                member.DOB = dtDOB.Value.Date;
                member.Phone = txtPhone.Text.Trim();
                member.Email = txtEmail.Text.Trim();
                member.Address = txtAddress.Text.Trim();
                member.JoinDate = dtJoinDate.Value.Date;

                MemberBL.AddMember(member);

                MessageBox.Show(
                    "Member added successfully!",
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
            centerPanel.Size = new Size(950, 700);
            centerPanel.BackColor = Color.White;
            centerPanel.Location = new Point(
                (this.Width - centerPanel.Width) / 2, 5);
            centerPanel.Anchor = AnchorStyles.None;
            this.Controls.Add(centerPanel);
            centerPanel.BringToFront();
        }

        private void CreateHeading()
        {
            lblHeading = new Label();
            lblHeading.Text = "ADD MEMBER";
            lblHeading.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeading.ForeColor = Color.DarkBlue;
            lblHeading.AutoSize = true;
            lblHeading.Location = new Point(20, 20);
            centerPanel.Controls.Add(lblHeading);
        }

        private void CreateNameControls()
        {
            Label lblName = new Label();
            lblName.Text = "Full Name";
            lblName.Location = new Point(100, 100);
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            txtName = new TextBox();
            txtName.Location = new Point(100, 130);
            txtName.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblName);
            centerPanel.Controls.Add(txtName);
        }

        private void CreateCNICControls()
        {
            Label lblCNIC = new Label();
            lblCNIC.Text = "CNIC";
            lblCNIC.Location = new Point(100, 190);
            lblCNIC.AutoSize = true;
            lblCNIC.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            txtCNIC = new TextBox();
            txtCNIC.Location = new Point(100, 220);
            txtCNIC.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblCNIC);
            centerPanel.Controls.Add(txtCNIC);
        }

        private void CreateGenderControls()
        {
            Label lblGender = new Label();
            lblGender.Text = "Gender";
            lblGender.Location = new Point(100, 280);
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            cmbGender = new ComboBox();
            cmbGender.Location = new Point(100, 310);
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
            lblDOB.Location = new Point(100, 370);
            lblDOB.AutoSize = true;
            lblDOB.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            dtDOB = new DateTimePicker();
            dtDOB.Location = new Point(100, 400);
            dtDOB.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblDOB);
            centerPanel.Controls.Add(dtDOB);
        }

        private void CreatePhoneControls()
        {
            Label lblPhone = new Label();
            lblPhone.Text = "Phone";
            lblPhone.Location = new Point(500, 100);
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            txtPhone = new TextBox();
            txtPhone.Location = new Point(500, 130);
            txtPhone.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblPhone);
            centerPanel.Controls.Add(txtPhone);
        }

        private void CreateEmailControls()
        {
            Label lblEmail = new Label();
            lblEmail.Text = "Email";
            lblEmail.Location = new Point(500, 190);
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            txtEmail = new TextBox();
            txtEmail.Location = new Point(500, 220);
            txtEmail.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblEmail);
            centerPanel.Controls.Add(txtEmail);
        }

        private void CreateAddressControls()
        {
            Label lblAddress = new Label();
            lblAddress.Text = "Address";
            lblAddress.Location = new Point(500, 280);
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            txtAddress = new TextBox();
            txtAddress.Location = new Point(500, 310);
            txtAddress.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblAddress);
            centerPanel.Controls.Add(txtAddress);
        }

        private void CreateJoinDateControls()
        {
            Label lblJoinDate = new Label();
            lblJoinDate.Text = "Join Date";
            lblJoinDate.Location = new Point(500, 370);
            lblJoinDate.AutoSize = true;
            lblJoinDate.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            dtJoinDate = new DateTimePicker();
            dtJoinDate.Location = new Point(500, 400);
            dtJoinDate.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblJoinDate);
            centerPanel.Controls.Add(dtJoinDate);
        }

        private void CreateAddMemberButton()
        {
            btnAddMember = new Button();
            btnAddMember.Text = "ADD MEMBER";
            btnAddMember.Size = new Size(220, 50);
            btnAddMember.Location = new Point(
                (centerPanel.Width - btnAddMember.Width) / 2, 450);
            btnAddMember.BackColor = Color.FromArgb(30, 58, 138);
            btnAddMember.ForeColor = Color.White;
            btnAddMember.FlatStyle = FlatStyle.Flat;
            btnAddMember.FlatAppearance.BorderSize = 0;
            btnAddMember.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnAddMember.Click += BtnAddMember_Click;
            centerPanel.Controls.Add(btnAddMember);
        }

        private void CreateBackButton()
        {
            btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Size = new Size(220, 50);
            btnBack.Location = new Point(
                (centerPanel.Width - btnBack.Width) / 2, 510);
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