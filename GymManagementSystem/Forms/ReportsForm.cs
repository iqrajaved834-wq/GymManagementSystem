using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using GymManagementSystem.BL;

namespace GymManagementSystem.Forms
{
    public partial class ReportsForm : Form
    {
        private TabControl tabControl;

        
        private TextBox txtMemberSearch;
        private DataGridView dgvMembers;

        
        private DateTimePicker dtpAttFrom, dtpAttTo;
        private DataGridView dgvAttendance;

        
        private ComboBox cmbPayStatus;
        private DataGridView dgvPayments;
        private Label lblTotalRevenue;

        
        private DateTimePicker dtpExpFrom, dtpExpTo;
        private ComboBox cmbExpType;
        private DataGridView dgvExpenses;
        private Label lblTotalExpenses;

        
        private Label lblRevenue, lblExpenses, lblProfit;

        private readonly string[] ExpenseTypes =
        {
            "All","Rent","Electricity","Water","Internet",
            "Salary","Equipment","Maintenance","Cleaning","Other"
        };

        public ReportsForm()
        {
            InitializeComponent();
            this.Load += ReportsForm_Load;
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            CreateUI();
        }

        private void CreateUI()
        {
            this.Controls.Clear();
            this.Text = "Reports";
            this.Size = new Size(1100, 720);
            this.BackColor = Color.White;

            Label lblHeading = new Label
            {
                Text = "Reports",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(30, 15),
                AutoSize = true
            };

            tabControl = new TabControl
            {
                Location = new Point(30, 55),
                Size = new Size(1020, 600),
                Font = new Font("Segoe UI", 9)
            };

            tabControl.TabPages.Add(BuildMembersTab());
            tabControl.TabPages.Add(BuildAttendanceTab());
            tabControl.TabPages.Add(BuildPaymentsTab());
            tabControl.TabPages.Add(BuildExpensesTab());
            tabControl.TabPages.Add(BuildProfitTab());

            this.Controls.Add(lblHeading);
            this.Controls.Add(tabControl);
        }

      
        private TabPage BuildMembersTab()
        {
            TabPage tab = new TabPage("👥  Members");

            txtMemberSearch = new TextBox
            {
                Location = new Point(10, 12),
                Width = 280,
                PlaceholderText = "Search by name or CNIC..."
            };

            Button btnSearch = MakeButton("Search", 305, 10, Color.SteelBlue);
            btnSearch.Click += (s, e) =>
                dgvMembers.DataSource = ReportsBL.GetMembersReport(txtMemberSearch.Text.Trim());

            Button btnAll = MakeButton("Show All", 390, 10, Color.Gray);
            btnAll.Click += (s, e) =>
            {
                txtMemberSearch.Clear();
                dgvMembers.DataSource = ReportsBL.GetMembersReport();
            };

            Button btnPrint = MakeButton("🖨 Print", 480, 10, Color.DarkBlue);
            btnPrint.Click += (s, e) => PrintGrid(dgvMembers, "Members Report");

            dgvMembers = MakeGrid(10, 48, 990, 490);
            dgvMembers.DataSource = ReportsBL.GetMembersReport();

            tab.Controls.Add(txtMemberSearch);
            tab.Controls.Add(btnSearch);
            tab.Controls.Add(btnAll);
            tab.Controls.Add(btnPrint);
            tab.Controls.Add(dgvMembers);
            return tab;
        }

        
        private TabPage BuildAttendanceTab()
        {
            TabPage tab = new TabPage("📋  Attendance");

            Label lblFrom = new Label { Text = "From:", Location = new Point(10, 15), AutoSize = true };
            dtpAttFrom = new DateTimePicker
            {
                Location = new Point(55, 12),
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddMonths(-1)
            };

            Label lblTo = new Label { Text = "To:", Location = new Point(205, 15), AutoSize = true };
            dtpAttTo = new DateTimePicker
            {
                Location = new Point(230, 12),
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            Button btnToday = MakeButton("Today", 375, 10, Color.SteelBlue, 65);
            Button btnWeek = MakeButton("This Week", 452, 10, Color.SteelBlue, 80);
            Button btnMonth = MakeButton("This Month", 544, 10, Color.SteelBlue, 90);
            Button btnRange = MakeButton("Search", 648, 10, Color.DarkGreen);
            Button btnPrint = MakeButton("🖨 Print", 733, 10, Color.DarkBlue);

            btnToday.Click += (s, e) =>
            {
                dtpAttFrom.Value = DateTime.Today;
                dtpAttTo.Value = DateTime.Today;
                dgvAttendance.DataSource = ReportsBL.GetAttendanceReport(DateTime.Today, DateTime.Today);
            };
            btnWeek.Click += (s, e) =>
            {
                dtpAttFrom.Value = DateTime.Today.AddDays(-7);
                dtpAttTo.Value = DateTime.Today;
                dgvAttendance.DataSource = ReportsBL.GetAttendanceReport(dtpAttFrom.Value, dtpAttTo.Value);
            };
            btnMonth.Click += (s, e) =>
            {
                dtpAttFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                dtpAttTo.Value = DateTime.Today;
                dgvAttendance.DataSource = ReportsBL.GetAttendanceReport(dtpAttFrom.Value, dtpAttTo.Value);
            };
            btnRange.Click += (s, e) =>
                dgvAttendance.DataSource = ReportsBL.GetAttendanceReport(dtpAttFrom.Value, dtpAttTo.Value);
            btnPrint.Click += (s, e) => PrintGrid(dgvAttendance, "Attendance Report");

            dgvAttendance = MakeGrid(10, 48, 990, 490);
            dgvAttendance.DataSource = ReportsBL.GetAttendanceReport(
                DateTime.Today.AddMonths(-1), DateTime.Today);

            tab.Controls.Add(lblFrom); tab.Controls.Add(dtpAttFrom);
            tab.Controls.Add(lblTo); tab.Controls.Add(dtpAttTo);
            tab.Controls.Add(btnToday); tab.Controls.Add(btnWeek);
            tab.Controls.Add(btnMonth); tab.Controls.Add(btnRange);
            tab.Controls.Add(btnPrint); tab.Controls.Add(dgvAttendance);
            return tab;
        }

       
        private TabPage BuildPaymentsTab()
        {
            TabPage tab = new TabPage("💰  Payments");

            Label lblStatus = new Label { Text = "Status:", Location = new Point(10, 15), AutoSize = true };
            cmbPayStatus = new ComboBox
            {
                Location = new Point(60, 12),
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPayStatus.Items.AddRange(new string[] { "All", "Paid", "Pending", "Partial" });
            cmbPayStatus.SelectedIndex = 0;

            Button btnFilter = MakeButton("Filter", 196, 10, Color.SteelBlue);
            Button btnPrint = MakeButton("🖨 Print", 281, 10, Color.DarkBlue);

            lblTotalRevenue = new Label
            {
                Text = "Total: Rs 0",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                Location = new Point(700, 13),
                AutoSize = true
            };

            btnFilter.Click += (s, e) =>
            {
                string st = cmbPayStatus.SelectedItem.ToString();
                dgvPayments.DataSource = ReportsBL.GetPaymentsReport(st);
                decimal rev = ReportsBL.GetTotalRevenue(st);
                lblTotalRevenue.Text = "Total: Rs " + rev.ToString("N0");
            };
            btnPrint.Click += (s, e) => PrintGrid(dgvPayments, "Payments Report");

            dgvPayments = MakeGrid(10, 48, 990, 490);
            dgvPayments.DataSource = ReportsBL.GetPaymentsReport();
            lblTotalRevenue.Text = "Total: Rs " + ReportsBL.GetTotalRevenue().ToString("N0");

            tab.Controls.Add(lblStatus); tab.Controls.Add(cmbPayStatus);
            tab.Controls.Add(btnFilter); tab.Controls.Add(btnPrint);
            tab.Controls.Add(lblTotalRevenue);
            tab.Controls.Add(dgvPayments);
            return tab;
        }

      
        private TabPage BuildExpensesTab()
        {
            TabPage tab = new TabPage("📉  Expenses");

            Label lblFrom = new Label { Text = "From:", Location = new Point(10, 15), AutoSize = true };
            dtpExpFrom = new DateTimePicker
            {
                Location = new Point(55, 12),
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
            };

            Label lblTo = new Label { Text = "To:", Location = new Point(200, 15), AutoSize = true };
            dtpExpTo = new DateTimePicker
            {
                Location = new Point(225, 12),
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            Label lblType = new Label { Text = "Type:", Location = new Point(375, 15), AutoSize = true };
            cmbExpType = new ComboBox
            {
                Location = new Point(415, 12),
                Width = 130,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbExpType.Items.AddRange(ExpenseTypes);
            cmbExpType.SelectedIndex = 0;

            Button btnFilter = MakeButton("Filter", 560, 10, Color.SteelBlue);
            Button btnPrint = MakeButton("🖨 Print", 645, 10, Color.DarkBlue);

            lblTotalExpenses = new Label
            {
                Text = "Total: Rs 0",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                Location = new Point(750, 13),
                AutoSize = true
            };

            btnFilter.Click += (s, e) =>
            {
                dgvExpenses.DataSource = ReportsBL.GetExpensesReport(
                    dtpExpFrom.Value, dtpExpTo.Value, cmbExpType.SelectedItem.ToString());
                lblTotalExpenses.Text = "Total: Rs " + ReportsBL.GetTotalExpenses().ToString("N0");
            };
            btnPrint.Click += (s, e) => PrintGrid(dgvExpenses, "Expenses Report");

            dgvExpenses = MakeGrid(10, 48, 990, 490);
            dgvExpenses.DataSource = ReportsBL.GetExpensesReport(
                new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today);
            lblTotalExpenses.Text = "Total: Rs " + ReportsBL.GetTotalExpenses().ToString("N0");

            tab.Controls.Add(lblFrom); tab.Controls.Add(dtpExpFrom);
            tab.Controls.Add(lblTo); tab.Controls.Add(dtpExpTo);
            tab.Controls.Add(lblType); tab.Controls.Add(cmbExpType);
            tab.Controls.Add(btnFilter); tab.Controls.Add(btnPrint);
            tab.Controls.Add(lblTotalExpenses);
            tab.Controls.Add(dgvExpenses);
            return tab;
        }

        private TabPage BuildProfitTab()
        {
            TabPage tab = new TabPage("📈  Revenue & Profit");

            Button btnCalc = MakeButton("Calculate", 10, 10, Color.DarkGreen, 110);
            Button btnPrint = MakeButton("🖨 Print", 135, 10, Color.DarkBlue);

            Panel summaryPanel = new Panel
            {
                Location = new Point(10, 55),
                Size = new Size(400, 200),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.AliceBlue
            };

            Label lblRCap = new Label
            {
                Text = "Total Revenue (Paid):",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(15, 20),
                AutoSize = true
            };
            lblRevenue = new Label
            {
                Text = "Rs 0",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                Location = new Point(220, 20),
                AutoSize = true
            };

            Label lblECap = new Label
            {
                Text = "Total Expenses:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(15, 70),
                AutoSize = true
            };
            lblExpenses = new Label
            {
                Text = "Rs 0",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                Location = new Point(220, 70),
                AutoSize = true
            };

            Label sep = new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Location = new Point(15, 115),
                Size = new Size(360, 2)
            };

            Label lblPCap = new Label
            {
                Text = "Net Profit:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(15, 130),
                AutoSize = true
            };
            lblProfit = new Label
            {
                Text = "Rs 0",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(220, 128),
                AutoSize = true
            };

            summaryPanel.Controls.Add(lblRCap); summaryPanel.Controls.Add(lblRevenue);
            summaryPanel.Controls.Add(lblECap); summaryPanel.Controls.Add(lblExpenses);
            summaryPanel.Controls.Add(sep);
            summaryPanel.Controls.Add(lblPCap); summaryPanel.Controls.Add(lblProfit);

            btnCalc.Click += (s, e) =>
            {
                decimal rev = ReportsBL.GetTotalRevenue("Paid");
                decimal exp = ReportsBL.GetTotalExpenses();
                decimal prof = ReportsBL.GetNetProfit();

                lblRevenue.Text = "Rs " + rev.ToString("N0");
                lblExpenses.Text = "Rs " + exp.ToString("N0");
                lblProfit.Text = "Rs " + prof.ToString("N0");
                lblProfit.ForeColor = prof >= 0 ? Color.DarkGreen : Color.DarkRed;
            };

            btnPrint.Click += (s, e) =>
            {
                PrintDocument pd = new PrintDocument();
                pd.PrintPage += (ps, pe) =>
                {
                    Graphics g = pe.Graphics;
                    Font hf = new Font("Segoe UI", 14, FontStyle.Bold);
                    Font bf = new Font("Segoe UI", 11);
                    int x = 80, y = 60;
                    g.DrawString("GYM MANAGEMENT — Profit Report", hf, Brushes.DarkBlue, x, y); y += 35;
                    g.DrawLine(Pens.DarkBlue, x, y, x + 400, y); y += 15;
                    g.DrawString("Total Revenue  : " + lblRevenue.Text, bf, Brushes.DarkGreen, x, y); y += 28;
                    g.DrawString("Total Expenses : " + lblExpenses.Text, bf, Brushes.DarkRed, x, y); y += 28;
                    g.DrawLine(Pens.Black, x, y, x + 300, y); y += 10;
                    g.DrawString("Net Profit     : " + lblProfit.Text,
                        new Font("Segoe UI", 12, FontStyle.Bold), Brushes.DarkBlue, x, y);
                };
                new PrintPreviewDialog { Document = pd, Width = 700, Height = 500 }.ShowDialog();
            };

           
            btnCalc.PerformClick();

            tab.Controls.Add(btnCalc);
            tab.Controls.Add(btnPrint);
            tab.Controls.Add(summaryPanel);
            return tab;
        }

       
        private void PrintGrid(DataGridView dgv, string title)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (s, e) =>
            {
                Graphics g = e.Graphics;
                Font titleF = new Font("Segoe UI", 13, FontStyle.Bold);
                Font headF = new Font("Segoe UI", 8, FontStyle.Bold);
                Font bodyF = new Font("Segoe UI", 8);
                int x = 30, y = 30, colW = 120;

                g.DrawString("GYM MANAGEMENT — " + title, titleF, Brushes.DarkBlue, x, y); y += 30;
                g.DrawString("Generated: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt"),
                    bodyF, Brushes.Gray, x, y); y += 20;

                // Headers
                for (int c = 0; c < dgv.Columns.Count && c < 6; c++)
                    g.DrawString(dgv.Columns[c].HeaderText, headF, Brushes.Black, x + c * colW, y);
                y += 18;
                g.DrawLine(Pens.Black, x, y, x + Math.Min(dgv.Columns.Count, 6) * colW, y); y += 5;

                // Rows
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (y > 1000) break;
                    for (int c = 0; c < dgv.Columns.Count && c < 6; c++)
                        g.DrawString(row.Cells[c].Value?.ToString() ?? "", bodyF,
                            Brushes.Black, x + c * colW, y);
                    y += 18;
                }
            };
            new PrintPreviewDialog { Document = pd, Width = 800, Height = 600 }.ShowDialog();
        }

        
        private Button MakeButton(string text, int x, int y, Color color, int width = 80)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 26),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8, FontStyle.Bold)
            };
        }

        private DataGridView MakeGrid(int x, int y, int w, int h)
        {
            return new DataGridView
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }
    }
}