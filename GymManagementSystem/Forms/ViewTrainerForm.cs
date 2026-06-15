using GymManagementSystem.BL;
using GymManagementSystem.DL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public partial class ViewTrainerForm : Form
    {
        private Label lblTitle;
        private DataGridView dgvTrainer;
        private Button btnRefresh;
        private Button btnBack;
        private Panel centerPanel;

        public ViewTrainerForm()
        {
            InitializeComponent();

            this.Load += ViewTrainerForm_Load;
        }
        private void ViewTrainerForm_Load(object sender, EventArgs e)
        {
            CreateCenterPanel();
            CreateHeading();
            CreateDataGrid();
            CreateRefreshButton();
            CreateBackButton();
            LoadTrainer();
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

        private void LoadTrainer()
        {
            dgvTrainer.DataSource = TrainerBL.GetAllTrainers();

            if (dgvTrainer.Columns.Count > 0)
            {
                if (dgvTrainer.Columns.Contains("TrainerID"))
                    dgvTrainer.Columns["TrainerID"].HeaderText = "ID";

                if (dgvTrainer.Columns.Contains("FullName"))
                    dgvTrainer.Columns["FullName"].HeaderText = "Name";

                if (dgvTrainer.Columns.Contains("CNIC"))
                    dgvTrainer.Columns["CNIC"].HeaderText = "CNIC";

                if (dgvTrainer.Columns.Contains("Gender"))
                    dgvTrainer.Columns["Gender"].HeaderText = "Gender";

                if (dgvTrainer.Columns.Contains("DOB"))
                    dgvTrainer.Columns["DOB"].HeaderText = "Date Of Birth";

                if (dgvTrainer.Columns.Contains("Phone"))
                    dgvTrainer.Columns["Phone"].HeaderText = "Phone";

                if (dgvTrainer.Columns.Contains("Email"))
                    dgvTrainer.Columns["Email"].HeaderText = "Email";

                if (dgvTrainer.Columns.Contains("Address"))
                    dgvTrainer.Columns["Address"].HeaderText = "Address";

                if (dgvTrainer.Columns.Contains("Specialization"))
                    dgvTrainer.Columns["Specialization"].HeaderText = "Specialization";

                if (dgvTrainer.Columns.Contains("Salary"))
                    dgvTrainer.Columns["Salary"].HeaderText = "Salary";

                if (dgvTrainer.Columns.Contains("JoinDate"))
                    dgvTrainer.Columns["JoinDate"].HeaderText = "Join Date";
            }
        }
        private void CreateDataGrid()
        {
            dgvTrainer = new DataGridView();

            dgvTrainer.Location = new Point(20, 80);
            dgvTrainer.Size = new Size(900, 500);

            dgvTrainer.ReadOnly = true;
            dgvTrainer.AllowUserToAddRows = false;
            dgvTrainer.AllowUserToDeleteRows = false;

            dgvTrainer.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvTrainer.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            centerPanel.Controls.Add(dgvTrainer);
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadTrainer();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}