using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using GymManagementSystem.BL;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    public partial class ExpenseForm : Form
    {
      
        private ComboBox cmbExpenseType;
        private TextBox txtAmount, txtDescription;
        private DateTimePicker dtpExpenseDate;
        private Button btnSave, btnClear;

     
        private bool isEditMode = false;
        private int editExpenseID = 0;
        private Label lblFormMode;

      
        private ComboBox cmbSearchType;
        private DateTimePicker dtpSearchDate;
        private Button btnSearchType, btnSearchDate, btnShowAll;

  
        private Label lblTotalExp, lblMonthlyExp;

  
        private DataGridView dgvExpenses;

        private readonly string[] ExpenseTypes =
        {
            "Rent", "Electricity", "Water", "Internet",
            "Salary", "Equipment", "Maintenance", "Cleaning", "Other"
        };

        public ExpenseForm()
        {
            InitializeComponent();
            this.Load += ExpenseForm_Load;
        }

        private void ExpenseForm_Load(object sender, EventArgs e)
        {
            CreateUI();
            LoadExpenses();
            UpdateStats();
        }

        private void CreateUI()
        {
            this.Controls.Clear();
            this.Text = "Expenses";
            this.Size = new Size(1100, 820);
            this.BackColor = Color.White;

            
            Label lblHeading = new Label
            {
                Text = "Expense Management",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(30, 15),
                AutoSize = true
            };

            Panel addPanel = new Panel
            {
                Location = new Point(30, 55),
                Size = new Size(1020, 175),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.AliceBlue
            };

            lblFormMode = new Label
            {
                Text = "Add New Expense",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(10, 10),
                AutoSize = true
            };

          
            Label lblTypeCap = new Label { Text = "Expense Type:", Location = new Point(10, 45), AutoSize = true };
            cmbExpenseType = new ComboBox
            {
                Location = new Point(110, 42),
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbExpenseType.Items.AddRange(ExpenseTypes);
            cmbExpenseType.SelectedIndex = 0;

            Label lblAmountCap = new Label { Text = "Amount (Rs):", Location = new Point(300, 45), AutoSize = true };
            txtAmount = new TextBox
            {
                Location = new Point(390, 42),
                Width = 140,
                PlaceholderText = "Enter amount"
            };

            Label lblDateCap = new Label { Text = "Date:", Location = new Point(560, 45), AutoSize = true };
            dtpExpenseDate = new DateTimePicker
            {
                Location = new Point(600, 42),
                Width = 150,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

      
            Label lblDescCap = new Label { Text = "Description:", Location = new Point(10, 95), AutoSize = true };
            txtDescription = new TextBox
            {
                Location = new Point(110, 90),
                Size = new Size(640, 55),
                Multiline = true,
                PlaceholderText = "Optional details..."
            };

           
            btnSave = new Button
            {
                Text = "✔ Save",
                Location = new Point(780, 42),
                Size = new Size(110, 35),
                BackColor = Color.DarkGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnSave.Click += BtnSave_Click;

            btnClear = new Button
            {
                Text = "✖ Clear",
                Location = new Point(780, 90),
                Size = new Size(110, 35),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnClear.Click += BtnClear_Click;

            addPanel.Controls.Add(lblFormMode);
            addPanel.Controls.Add(lblTypeCap);
            addPanel.Controls.Add(cmbExpenseType);
            addPanel.Controls.Add(lblAmountCap);
            addPanel.Controls.Add(txtAmount);
            addPanel.Controls.Add(lblDateCap);
            addPanel.Controls.Add(dtpExpenseDate);
            addPanel.Controls.Add(lblDescCap);
            addPanel.Controls.Add(txtDescription);
            addPanel.Controls.Add(btnSave);
            addPanel.Controls.Add(btnClear);

            
            Panel statsPanel = new Panel
            {
                Location = new Point(30, 245),
                Size = new Size(1020, 45),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LavenderBlush
            };

            Label lblTotalCap = new Label
            {
                Text = "Total Expenses:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(10, 13),
                AutoSize = true
            };
            lblTotalExp = new Label
            {
                Text = "Rs 0",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                Location = new Point(120, 13),
                AutoSize = true
            };

            Label lblMonthlyCap = new Label
            {
                Text = "This Month:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(280, 13),
                AutoSize = true
            };
            lblMonthlyExp = new Label
            {
                Text = "Rs 0",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DarkOrange,
                Location = new Point(360, 13),
                AutoSize = true
            };

            statsPanel.Controls.Add(lblTotalCap);
            statsPanel.Controls.Add(lblTotalExp);
            statsPanel.Controls.Add(lblMonthlyCap);
            statsPanel.Controls.Add(lblMonthlyExp);

            
            Panel searchPanel = new Panel
            {
                Location = new Point(30, 303),
                Size = new Size(1020, 48),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            Label lblSTypeCap = new Label { Text = "Search by Type:", Location = new Point(10, 14), AutoSize = true };
            cmbSearchType = new ComboBox
            {
                Location = new Point(115, 11),
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbSearchType.Items.Add("All");
            cmbSearchType.Items.AddRange(ExpenseTypes);
            cmbSearchType.SelectedIndex = 0;

            btnSearchType = new Button
            {
                Text = "Search",
                Location = new Point(268, 10),
                Size = new Size(70, 26),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearchType.Click += BtnSearchType_Click;

            Label lblSDateCap = new Label { Text = "Search by Date:", Location = new Point(370, 14), AutoSize = true };
            dtpSearchDate = new DateTimePicker
            {
                Location = new Point(475, 11),
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            btnSearchDate = new Button
            {
                Text = "Search",
                Location = new Point(618, 10),
                Size = new Size(70, 26),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearchDate.Click += BtnSearchDate_Click;

            btnShowAll = new Button
            {
                Text = "Show All",
                Location = new Point(703, 10),
                Size = new Size(80, 26),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnShowAll.Click += (s, e) => { LoadExpenses(); ClearFields(); };

            searchPanel.Controls.Add(lblSTypeCap);
            searchPanel.Controls.Add(cmbSearchType);
            searchPanel.Controls.Add(btnSearchType);
            searchPanel.Controls.Add(lblSDateCap);
            searchPanel.Controls.Add(dtpSearchDate);
            searchPanel.Controls.Add(btnSearchDate);
            searchPanel.Controls.Add(btnShowAll);

            
            Label lblGrid = new Label
            {
                Text = "Expense Records",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(30, 364),
                AutoSize = true
            };

            dgvExpenses = new DataGridView
            {
                Location = new Point(30, 388),
                Size = new Size(1020, 370),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            dgvExpenses.CellClick += DgvExpenses_CellClick;

        
            this.Controls.Add(lblHeading);
            this.Controls.Add(addPanel);
            this.Controls.Add(statsPanel);
            this.Controls.Add(searchPanel);
            this.Controls.Add(lblGrid);
            this.Controls.Add(dgvExpenses);
        }

       
        private void LoadExpenses()
        {
            dgvExpenses.DataSource = ExpenseBL.GetAllExpenses();

            if (dgvExpenses.Columns["UpdateBtn"] == null)
            {
                dgvExpenses.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "UpdateBtn",
                    Text = "Edit",
                    UseColumnTextForButtonValue = true,
                    Width = 65
                });
            }
            if (dgvExpenses.Columns["DeleteBtn"] == null)
            {
                dgvExpenses.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "DeleteBtn",
                    Text = "Delete",
                    UseColumnTextForButtonValue = true,
                    Width = 70
                });
            }
        }

 
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ExpenseModel expense = new ExpenseModel
            {
                ExpenseType = cmbExpenseType.SelectedItem.ToString(),
                Amount = amount,
                ExpenseDate = dtpExpenseDate.Value.Date,
                Description = txtDescription.Text.Trim()
            };

            bool result;

            if (!isEditMode)
            {
                result = ExpenseBL.AddExpense(expense);
                if (result)
                    MessageBox.Show("Expense saved successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                expense.ExpenseID = editExpenseID;
                result = ExpenseBL.UpdateExpense(expense);
                if (result)
                    MessageBox.Show("Expense updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                isEditMode = false;
                editExpenseID = 0;
                lblFormMode.Text = "Add New Expense";
                lblFormMode.ForeColor = Color.DarkBlue;
                btnSave.Text = "✔ Save";
                btnSave.BackColor = Color.DarkGreen;
            }

            if (result)
            {
                LoadExpenses();
                UpdateStats();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Operation failed.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

   
        private void DgvExpenses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = dgvExpenses.Columns[e.ColumnIndex].Name;
            int id = Convert.ToInt32(dgvExpenses.Rows[e.RowIndex].Cells["ExpenseID"].Value);

            if (col == "DeleteBtn")
            {
                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete this expense?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    ExpenseBL.DeleteExpense(id);
                    LoadExpenses();
                    UpdateStats();
                }
            }

            if (col == "UpdateBtn")
            {
                // Load row into form fields
                DataGridViewRow row = dgvExpenses.Rows[e.RowIndex];

                editExpenseID = id;
                isEditMode = true;

                string type = row.Cells["ExpenseType"].Value.ToString();
                int typeIdx = cmbExpenseType.Items.IndexOf(type);
                cmbExpenseType.SelectedIndex = typeIdx >= 0 ? typeIdx : 0;

                txtAmount.Text = row.Cells["Amount"].Value.ToString();
                dtpExpenseDate.Value = Convert.ToDateTime(row.Cells["ExpenseDate"].Value);
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";

                lblFormMode.Text = "✏ Edit Expense  (ID: " + id + ")";
                lblFormMode.ForeColor = Color.DarkOrange;
                btnSave.Text = "✔ Update";
                btnSave.BackColor = Color.DarkOrange;

                // Scroll to top so user sees the form
                this.AutoScrollPosition = new System.Drawing.Point(0, 0);
            }
        }

    
        private void BtnSearchType_Click(object sender, EventArgs e)
        {
            string selected = cmbSearchType.SelectedItem.ToString();
            dgvExpenses.DataSource = selected == "All"
                ? ExpenseBL.GetAllExpenses()
                : ExpenseBL.SearchByType(selected);
        }

        private void BtnSearchDate_Click(object sender, EventArgs e)
        {
            dgvExpenses.DataSource = ExpenseBL.SearchByDate(dtpSearchDate.Value);
        }

   
        private void UpdateStats()
        {
            lblTotalExp.Text = "Rs " + ExpenseBL.GetTotalExpenses().ToString("N0");
            lblMonthlyExp.Text = "Rs " + ExpenseBL.GetMonthlyExpenses().ToString("N0");
        }

    
        private void BtnClear_Click(object sender, EventArgs e)
        {
            isEditMode = false;
            editExpenseID = 0;
            lblFormMode.Text = "Add New Expense";
            lblFormMode.ForeColor = Color.DarkBlue;
            btnSave.Text = "✔ Save";
            btnSave.BackColor = Color.DarkGreen;
            ClearFields();
        }

        private void ClearFields()
        {
            cmbExpenseType.SelectedIndex = 0;
            txtAmount.Clear();
            dtpExpenseDate.Value = DateTime.Today;
            txtDescription.Clear();
        }
    }
}