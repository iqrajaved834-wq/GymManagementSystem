using GymManagementSystem.BL;
using GymManagementSystem.DL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public partial class ViewMemberForm : Form
    {
        private Label lblTitle;
        private DataGridView dgvMembers;
        private Button btnRefresh;
        private Button btnBack;
        private Panel centerPanel;

        public ViewMemberForm()
        {
            InitializeComponent();

            this.Load += ViewMemberForm_Load;
        }
        private void ViewMemberForm_Load(object sender, EventArgs e)
        {
            CreateCenterPanel();
            CreateHeading();
            CreateDataGrid();
            CreateRefreshButton();
            CreateBackButton();
            LoadMembers();
        }

       
       
        private void CreateCenterPanel()
        {
            centerPanel = new Panel();

            centerPanel.Size = new Size(950, 700);
            centerPanel.BackColor = Color.White;

            centerPanel.Left = (this.ClientSize.Width - centerPanel.Width) / 2;
            centerPanel.Location = new Point(
           (this.Width - centerPanel.Width) / 2,
             5

 );
            centerPanel.Anchor = AnchorStyles.None;

            this.Controls.Add(centerPanel);

            centerPanel.BringToFront();
        }

        private Label lblHeading;

        private void CreateHeading()
        {
            lblHeading = new Label();

            lblHeading.Text = "VIEW MEMBERS";
            lblHeading.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(30, 58, 138);
            lblHeading.AutoSize = true;
            lblHeading.Location = new Point(20, 20);

            centerPanel.Controls.Add(lblHeading);
        }
       
        private void CreateRefreshButton()
        {
            btnRefresh = new Button();

            btnRefresh.Text = "Refresh";
            btnRefresh.Size = new Size(120, 40);
            btnRefresh.Location = new Point(30, 650);
            btnRefresh.BackColor = Color.FromArgb(15, 23, 42);
            btnRefresh.Click += BtnRefresh_Click;

            centerPanel.Controls.Add(btnRefresh);
        }

        private void CreateBackButton()
        {
            btnBack = new Button();

            btnBack.Text = "Back";
            btnBack.Size = new Size(120, 40);
            btnBack.Location = new Point(170, 650);
            btnBack.BackColor = Color.FromArgb(15, 23, 42);
            btnBack.Click += BtnBack_Click;

            centerPanel.Controls.Add(btnBack);
        }

        private void LoadMembers()
        {
            dgvMembers.DataSource = MemberBL.GetAllMembers();

            if (dgvMembers.Columns.Count > 0)
            {
                if (dgvMembers.Columns.Contains("MemberID"))
                    dgvMembers.Columns["MemberID"].HeaderText = "ID";

                if (dgvMembers.Columns.Contains("FullName"))
                    dgvMembers.Columns["FullName"].HeaderText = "Name";

                if (dgvMembers.Columns.Contains("CNIC"))
                    dgvMembers.Columns["CNIC"].HeaderText = "CNIC";

                if (dgvMembers.Columns.Contains("Gender"))
                    dgvMembers.Columns["Gender"].HeaderText = "Gender";

                if (dgvMembers.Columns.Contains("DOB"))
                    dgvMembers.Columns["DOB"].HeaderText = "Date Of Birth";

                if (dgvMembers.Columns.Contains("Phone"))
                    dgvMembers.Columns["Phone"].HeaderText = "Phone";

                if (dgvMembers.Columns.Contains("Email"))
                    dgvMembers.Columns["Email"].HeaderText = "Email";

                if (dgvMembers.Columns.Contains("Address"))
                    dgvMembers.Columns["Address"].HeaderText = "Address";

                if (dgvMembers.Columns.Contains("JoinDate"))
                    dgvMembers.Columns["JoinDate"].HeaderText = "Join Date";
            }
        }
        private void CreateDataGrid()
        {
            dgvMembers = new DataGridView();

            dgvMembers.Location = new Point(20, 80);
            dgvMembers.Size = new Size(900, 500);

            dgvMembers.ReadOnly = true;
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.AllowUserToDeleteRows = false;

            dgvMembers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvMembers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            centerPanel.Controls.Add(dgvMembers);
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadMembers();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}