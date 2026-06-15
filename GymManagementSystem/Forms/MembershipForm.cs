using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using GymManagementSystem.BL;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    public partial class MembershipForm : Form
    {
      
        private int _selectedMemberID = 0;
        private int _selectedPlanID = 0;
        private int _selectedDuration = 0;  
        private string _selectedMemberName = "";
        private string _selectedPlanName = "";

      
        private DataGridView dgvMembers, dgvPlans;

    
        private Label lblSelectedMember, lblSelectedPlan;
        private Label lblStartDate, lblEndDate;

       
        private Button btnAssign;

     
        private DataGridView dgvMemberships;

        public MembershipForm()
        {
            InitializeComponent();
            this.Load += MembershipForm_Load;
        }

        private void MembershipForm_Load(object sender, EventArgs e)
        {
            CreateUI();
            LoadSelectionGrids();
            LoadMemberships();
        }

        private void CreateUI()
        {
            this.Controls.Clear();
            this.Text = "Membership Assignment";
            this.Size = new Size(1100, 800);
            this.BackColor = Color.White;

          
            Label lblHeading = new Label
            {
                Text = "Membership Assignment",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(30, 15),
                AutoSize = true
            };

          
            Label lblStep1 = new Label
            {
                Text = "Step 1 — Click a Member to select",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray,
                Location = new Point(30, 55),
                AutoSize = true
            };

            dgvMembers = new DataGridView
            {
                Location = new Point(30, 75),
                Size = new Size(490, 160),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            dgvMembers.CellClick += DgvMembers_CellClick;

      
            Label lblStep2 = new Label
            {
                Text = "Step 2 — Click a Plan to select",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray,
                Location = new Point(560, 55),
                AutoSize = true
            };

            dgvPlans = new DataGridView
            {
                Location = new Point(560, 75),
                Size = new Size(490, 160),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            dgvPlans.CellClick += DgvPlans_CellClick;

         
            Label lblStep3 = new Label
            {
                Text = "Step 3 — Confirm & Assign",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray,
                Location = new Point(30, 255),
                AutoSize = true
            };

            Panel summaryPanel = new Panel
            {
                Location = new Point(30, 275),
                Size = new Size(1020, 60),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.AliceBlue
            };

            Label lblMemberCaption = new Label
            {
                Text = "Member:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };
            lblSelectedMember = new Label
            {
                Text = "— none selected —",
                ForeColor = Color.DarkRed,
                Location = new Point(70, 10),
                AutoSize = true
            };

            Label lblPlanCaption = new Label
            {
                Text = "Plan:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(280, 10),
                AutoSize = true
            };
            lblSelectedPlan = new Label
            {
                Text = "— none selected —",
                ForeColor = Color.DarkRed,
                Location = new Point(320, 10),
                AutoSize = true
            };

            Label lblStartCaption = new Label
            {
                Text = "Start:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(550, 10),
                AutoSize = true
            };
            lblStartDate = new Label
            {
                Text = "—",
                ForeColor = Color.DarkGreen,
                Location = new Point(590, 10),
                AutoSize = true
            };

            Label lblEndCaption = new Label
            {
                Text = "End:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(720, 10),
                AutoSize = true
            };
            lblEndDate = new Label
            {
                Text = "—",
                ForeColor = Color.DarkGreen,
                Location = new Point(755, 10),
                AutoSize = true
            };

            btnAssign = new Button
            {
                Text = "ASSIGN MEMBERSHIP",
                Location = new Point(860, 8),
                Size = new Size(150, 30),
                BackColor = Color.DarkBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnAssign.Click += BtnAssign_Click;

            summaryPanel.Controls.Add(lblMemberCaption);
            summaryPanel.Controls.Add(lblSelectedMember);
            summaryPanel.Controls.Add(lblPlanCaption);
            summaryPanel.Controls.Add(lblSelectedPlan);
            summaryPanel.Controls.Add(lblStartCaption);
            summaryPanel.Controls.Add(lblStartDate);
            summaryPanel.Controls.Add(lblEndCaption);
            summaryPanel.Controls.Add(lblEndDate);
            summaryPanel.Controls.Add(btnAssign);

          
            Label lblAssigned = new Label
            {
                Text = "Assigned Memberships",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(30, 355),
                AutoSize = true
            };

            dgvMemberships = new DataGridView
            {
                Location = new Point(30, 380),
                Size = new Size(1020, 340),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            dgvMemberships.CellClick += DgvMemberships_CellClick;

            // ── Add everything to Form ────────────────────────────────
            this.Controls.Add(lblHeading);
            this.Controls.Add(lblStep1);
            this.Controls.Add(dgvMembers);
            this.Controls.Add(lblStep2);
            this.Controls.Add(dgvPlans);
            this.Controls.Add(lblStep3);
            this.Controls.Add(summaryPanel);
            this.Controls.Add(lblAssigned);
            this.Controls.Add(dgvMemberships);
        }

       
        private void LoadSelectionGrids()
        {
            dgvMembers.DataSource = MemberBL.GetAllMembers();
            dgvPlans.DataSource = PlanBL.GetAllPlans();
        }

  
        private void LoadMemberships()
        {
            dgvMemberships.DataSource = MembershipBL.GetAllMemberships();

            if (dgvMemberships.Columns["DeleteBtn"] == null)
            {
                DataGridViewButtonColumn deleteCol = new DataGridViewButtonColumn
                {
                    Name = "DeleteBtn",
                    Text = "Delete",
                    UseColumnTextForButtonValue = true,
                    Width = 80
                };
                dgvMemberships.Columns.Add(deleteCol);
            }
        }

       
        private void DgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            _selectedMemberID = Convert.ToInt32(dgvMembers.Rows[e.RowIndex].Cells["MemberID"].Value);
            _selectedMemberName = dgvMembers.Rows[e.RowIndex].Cells["FullName"].Value.ToString();
            lblSelectedMember.Text = _selectedMemberName;
            lblSelectedMember.ForeColor = Color.DarkGreen;

           
            dgvMembers.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightBlue;

            RecalculateDates();
        }

     
        private void DgvPlans_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            _selectedPlanID = Convert.ToInt32(dgvPlans.Rows[e.RowIndex].Cells["PlanID"].Value);
            _selectedPlanName = dgvPlans.Rows[e.RowIndex].Cells["PlanName"].Value.ToString();
            _selectedDuration = Convert.ToInt32(dgvPlans.Rows[e.RowIndex].Cells["DurationMonths"].Value);

            lblSelectedPlan.Text = _selectedPlanName;
            lblSelectedPlan.ForeColor = Color.DarkGreen;

          
            dgvPlans.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightBlue;

            RecalculateDates();
        }

    
        private void RecalculateDates()
        {
            if (_selectedPlanID <= 0) return;  

            DateTime start = DateTime.Today;
            DateTime end = start.AddMonths(_selectedDuration);

            lblStartDate.Text = start.ToString("dd-MMM-yyyy");
            lblEndDate.Text = end.ToString("dd-MMM-yyyy");
        }

     
        private void BtnAssign_Click(object sender, EventArgs e)
        {
            if (_selectedMemberID <= 0)
            {
                MessageBox.Show("Please select a Member first!", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_selectedPlanID <= 0)
            {
                MessageBox.Show("Please select a Plan first!", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime start = DateTime.Today;
            DateTime end = start.AddMonths(_selectedDuration);

            MembershipModel m = new MembershipModel
            {
                MemberID = _selectedMemberID,
                PlanID = _selectedPlanID,
                StartDate = start,
                EndDate = end,
                Status = "Active"
            };

            bool result = MembershipBL.AssignMembership(m);

            if (result)
            {
                MessageBox.Show(
                    $"Membership assigned!\n\nMember : {_selectedMemberName}\nPlan   : {_selectedPlanName}\nStart  : {start:dd-MMM-yyyy}\nEnd    : {end:dd-MMM-yyyy}\nStatus : Active",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ResetSelection();
                LoadMemberships();
            }
            else
            {
                MessageBox.Show("Failed to assign membership.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    
        private void DgvMemberships_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvMemberships.Columns[e.ColumnIndex].Name == "DeleteBtn")
            {
                int id = Convert.ToInt32(dgvMemberships.Rows[e.RowIndex].Cells["MembershipID"].Value);

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete this membership?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    MembershipBL.DeleteMembership(id);
                    LoadMemberships();
                }
            }
        }

    
        private void ResetSelection()
        {
            _selectedMemberID = 0;
            _selectedPlanID = 0;
            _selectedDuration = 0;
            _selectedMemberName = "";
            _selectedPlanName = "";

            lblSelectedMember.Text = "— none selected —";
            lblSelectedMember.ForeColor = Color.DarkRed;
            lblSelectedPlan.Text = "— none selected —";
            lblSelectedPlan.ForeColor = Color.DarkRed;
            lblStartDate.Text = "—";
            lblEndDate.Text = "—";

            foreach (DataGridViewRow row in dgvMembers.Rows)
                row.DefaultCellStyle.BackColor = Color.White;
            foreach (DataGridViewRow row in dgvPlans.Rows)
                row.DefaultCellStyle.BackColor = Color.White;
        }
    }
}