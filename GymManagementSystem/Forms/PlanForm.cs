using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using GymManagementSystem.BL;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    public partial class PlanForm : Form
    {
        private TextBox txtPlanName, txtDuration, txtPrice, txtDescription;
        private Button btnAdd;
        private DataGridView dgvPlans;

        public PlanForm()
        {
            InitializeComponent();
            this.Load += PlanForm_Load;
        }

        private void PlanForm_Load(object sender, EventArgs e)
        {
            CreateUI();
            LoadPlans();
        }

        private void CreateUI()
        {
            this.Controls.Clear();
            this.Text = "Plan Management";
            this.Size = new Size(1000, 620);
            this.BackColor = Color.White;

            
            Label lblHeading = new Label
            {
                Text = "Add Plan",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(50, 20),
                AutoSize = true
            };

        
            int y = 70;

            Label lblName = new Label { Text = "Plan Name", Location = new Point(50, y), AutoSize = true };
            txtPlanName = new TextBox { Location = new Point(50, y + 20), Width = 160, PlaceholderText = "Enter plan name" };

            Label lblDuration = new Label { Text = "Duration (Months)", Location = new Point(240, y), AutoSize = true };
            txtDuration = new TextBox { Location = new Point(240, y + 20), Width = 160, PlaceholderText = "e.g. 3" };

            Label lblPrice = new Label { Text = "Price", Location = new Point(430, y), AutoSize = true };
            txtPrice = new TextBox { Location = new Point(430, y + 20), Width = 160, PlaceholderText = "e.g. 5000" };

            Label lblDesc = new Label { Text = "Description", Location = new Point(620, y), AutoSize = true };
            txtDescription = new TextBox { Location = new Point(620, y + 20), Width = 160, PlaceholderText = "Optional" };

            btnAdd = new Button
            {
                Text = "ADD",
                Location = new Point(810, y + 18),
                Size = new Size(100, 28),
                BackColor = Color.DarkBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnAdd.Click += BtnAdd_Click;

      
            dgvPlans = new DataGridView
            {
                Location = new Point(50, 130),
                Size = new Size(900, 420),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            dgvPlans.CellClick += DgvPlans_CellClick;

         
            this.Controls.Add(lblHeading);
            this.Controls.Add(lblName);
            this.Controls.Add(txtPlanName);
            this.Controls.Add(lblDuration);
            this.Controls.Add(txtDuration);
            this.Controls.Add(lblPrice);
            this.Controls.Add(txtPrice);
            this.Controls.Add(lblDesc);
            this.Controls.Add(txtDescription);
            this.Controls.Add(btnAdd);
            this.Controls.Add(dgvPlans);
        }

        private void LoadPlans()
        {
            dgvPlans.DataSource = PlanBL.GetAllPlans();

            if (dgvPlans.Columns["DeleteBtn"] == null)
            {
                DataGridViewButtonColumn deleteCol = new DataGridViewButtonColumn
                {
                    Name = "DeleteBtn",
                    Text = "Delete",
                    UseColumnTextForButtonValue = true,
                    Width = 80
                };
                dgvPlans.Columns.Add(deleteCol);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlanName.Text) ||
                string.IsNullOrWhiteSpace(txtDuration.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Plan Name, Duration, and Price are required!", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtDuration.Text, out int duration))
            {
                MessageBox.Show("Duration must be a whole number!", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Price must be a valid number!", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PlanModel plan = new PlanModel
            {
                PlanName = txtPlanName.Text.Trim(),
                DurationMonths = duration,
                Price = price,
                Description = txtDescription.Text.Trim()
            };

            bool result = PlanBL.AddPlan(plan);

            if (result)
            {
                MessageBox.Show("Plan added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPlans();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Failed to add plan.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvPlans_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvPlans.Columns[e.ColumnIndex].Name == "DeleteBtn")
            {
                int id = Convert.ToInt32(dgvPlans.Rows[e.RowIndex].Cells["PlanID"].Value);

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete this plan?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    PlanBL.DeletePlan(id);
                    LoadPlans();
                }
            }
        }

        private void ClearFields()
        {
            txtPlanName.Clear();
            txtDuration.Clear();
            txtPrice.Clear();
            txtDescription.Clear();
        }
    }
}