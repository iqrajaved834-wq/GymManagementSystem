using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using GymManagementSystem.BL;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    public partial class AttendanceForm : Form
    {
        
        private TextBox txtMemberID;
        private Button btnLoadMember;
        private Label lblMemberName, lblMemberStatus;

       
        private Label lblDate, lblTime;
        private Button btnMarkAttendance;

   
        private TextBox txtSearchName;
        private DateTimePicker dtpSearchDate;
        private Button btnSearchName, btnSearchDate, btnShowAll;

    
        private Label lblTodayCount, lblMonthCount;

   
        private DataGridView dgvAttendance;

        
        private System.Windows.Forms.Timer _clock;
        private int _loadedMemberID = 0;

        public AttendanceForm()
        {
            InitializeComponent();
            this.Load += AttendanceForm_Load;
        }

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            CreateUI();
            LoadAttendance();
            UpdateStats();
            StartClock();
        }

        private void CreateUI()
        {
            this.Controls.Clear();
            this.Text = "Attendance";
            this.Size = new Size(1100, 820);
            this.BackColor = Color.White;

           
            Label lblHeading = new Label
            {
                Text = "Mark Attendance",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(30, 15),
                AutoSize = true
            };

            
            Panel topPanel = new Panel
            {
                Location = new Point(30, 55),
                Size = new Size(1020, 90),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.AliceBlue
            };

            Label lblIDCap = new Label { Text = "Member ID:", Location = new Point(10, 30), AutoSize = true };
            txtMemberID = new TextBox { Location = new Point(90, 27), Width = 100, PlaceholderText = "e.g. 1" };

            btnLoadMember = new Button
            {
                Text = "Load",
                Location = new Point(205, 25),
                Size = new Size(65, 26),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLoadMember.Click += BtnLoadMember_Click;

            Label lblNameCap = new Label
            {
                Text = "Member Name:",
                Location = new Point(300, 15),
                AutoSize = true
            };
            lblMemberName = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                Location = new Point(300, 35),
                AutoSize = true
            };

            Label lblStatusCap = new Label
            {
                Text = "Membership Status:",
                Location = new Point(550, 15),
                AutoSize = true
            };
            lblMemberStatus = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DarkOrange,
                Location = new Point(550, 35),
                AutoSize = true
            };

            topPanel.Controls.Add(lblIDCap);
            topPanel.Controls.Add(txtMemberID);
            topPanel.Controls.Add(btnLoadMember);
            topPanel.Controls.Add(lblNameCap);
            topPanel.Controls.Add(lblMemberName);
            topPanel.Controls.Add(lblStatusCap);
            topPanel.Controls.Add(lblMemberStatus);

           
            Panel midPanel = new Panel
            {
                Location = new Point(30, 160),
                Size = new Size(1020, 70),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.Blue
            };

            Label lblDateCap = new Label { Text = "Date:", Location = new Point(10, 25), AutoSize = true };
            lblDate = new Label
            {
                Text = DateTime.Today.ToString("dd-MMM-yyyy"),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(55, 23),
                AutoSize = true
            };

            Label lblTimeCap = new Label { Text = "Time:", Location = new Point(220, 25), AutoSize = true };
            lblTime = new Label
            {
                Text = DateTime.Now.ToString("hh:mm:ss tt"),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(265, 23),
                AutoSize = true
            };

            btnMarkAttendance = new Button
            {
                Text = "✔ Mark Attendance",
                Location = new Point(800, 18),
                Size = new Size(180, 35),
                BackColor = Color.DarkGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnMarkAttendance.Click += BtnMarkAttendance_Click;

            midPanel.Controls.Add(lblDateCap);
            midPanel.Controls.Add(lblDate);
            midPanel.Controls.Add(lblTimeCap);
            midPanel.Controls.Add(lblTime);
            midPanel.Controls.Add(btnMarkAttendance);

            
            Panel statsPanel = new Panel
            {
                Location = new Point(30, 245),
                Size = new Size(1020, 50),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LavenderBlush
            };

            Label lblTodayCap = new Label
            {
                Text = "Today's Attendance:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(10, 15),
                AutoSize = true
            };
            lblTodayCount = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                Location = new Point(150, 15),
                AutoSize = true
            };

            Label lblMonthCap = new Label
            {
                Text = "This Month:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(250, 15),
                AutoSize = true
            };
            lblMonthCount = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(340, 15),
                AutoSize = true
            };

            statsPanel.Controls.Add(lblTodayCap);
            statsPanel.Controls.Add(lblTodayCount);
            statsPanel.Controls.Add(lblMonthCap);
            statsPanel.Controls.Add(lblMonthCount);

            
            Panel searchPanel = new Panel
            {
                Location = new Point(30, 308),
                Size = new Size(1020, 50),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            Label lblSearchName = new Label { Text = "Search by Name:", Location = new Point(10, 15), AutoSize = true };
            txtSearchName = new TextBox { Location = new Point(120, 12), Width = 160, PlaceholderText = "Member name..." };

            btnSearchName = new Button
            {
                Text = "Search",
                Location = new Point(292, 10),
                Size = new Size(70, 26),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearchName.Click += BtnSearchName_Click;

            Label lblSearchDate = new Label { Text = "Search by Date:", Location = new Point(400, 15), AutoSize = true };
            dtpSearchDate = new DateTimePicker
            {
                Location = new Point(500, 12),
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            btnSearchDate = new Button
            {
                Text = "Search",
                Location = new Point(643, 10),
                Size = new Size(70, 26),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearchDate.Click += BtnSearchDate_Click;

            btnShowAll = new Button
            {
                Text = "Show All",
                Location = new Point(730, 10),
                Size = new Size(80, 26),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnShowAll.Click += (s, e) => LoadAttendance();

            searchPanel.Controls.Add(lblSearchName);
            searchPanel.Controls.Add(txtSearchName);
            searchPanel.Controls.Add(btnSearchName);
            searchPanel.Controls.Add(lblSearchDate);
            searchPanel.Controls.Add(dtpSearchDate);
            searchPanel.Controls.Add(btnSearchDate);
            searchPanel.Controls.Add(btnShowAll);

            
            Label lblHistory = new Label
            {
                Text = "Attendance History",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(30, 370),
                AutoSize = true
            };

            dgvAttendance = new DataGridView
            {
                Location = new Point(30, 395),
                Size = new Size(1020, 360),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

           
            this.Controls.Add(lblHeading);
            this.Controls.Add(topPanel);
            this.Controls.Add(midPanel);
            this.Controls.Add(statsPanel);
            this.Controls.Add(searchPanel);
            this.Controls.Add(lblHistory);
            this.Controls.Add(dgvAttendance);
        }

       
        private void StartClock()
        {
            _clock = new System.Windows.Forms.Timer();
            _clock.Interval = 1000;
            _clock.Tick += (s, e) =>
            {
                lblDate.Text = DateTime.Today.ToString("dd-MMM-yyyy");
                lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
            };
            _clock.Start();
        }

        
        private void BtnLoadMember_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMemberID.Text, out int id))
            {
                MessageBox.Show("Please enter a valid Member ID.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = AttendanceBL.GetMemberInfo(id);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No member found with that ID.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblMemberName.Text = "—";
                lblMemberStatus.Text = "—";
                _loadedMemberID = 0;
                return;
            }

            DataRow row = dt.Rows[0];
            _loadedMemberID = id;
            lblMemberName.Text = row["FullName"].ToString();
            lblMemberStatus.Text = row["MembershipStatus"] == DBNull.Value
                                   ? "No Membership"
                                   : row["MembershipStatus"].ToString();

          
            lblMemberStatus.ForeColor = lblMemberStatus.Text == "Active"
                                        ? Color.DarkGreen : Color.DarkRed;
        }

       
        private void BtnMarkAttendance_Click(object sender, EventArgs e)
        {
            if (_loadedMemberID <= 0)
            {
                MessageBox.Show("Please load a member first.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (AttendanceBL.AlreadyMarkedToday(_loadedMemberID))
            {
                MessageBox.Show(
                    $"Attendance already marked today for:\n{lblMemberName.Text}",
                    "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AttendanceModel a = new AttendanceModel
            {
                MemberID = _loadedMemberID,
                AttendanceDate = DateTime.Today,
                AttendanceTime = DateTime.Now.TimeOfDay
            };

            bool result = AttendanceBL.MarkAttendance(a);

            if (result)
            {
                MessageBox.Show(
                    $"Attendance marked!\n\nMember : {lblMemberName.Text}\nDate   : {DateTime.Today:dd-MMM-yyyy}\nTime   : {DateTime.Now:hh:mm tt}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadAttendance();
                UpdateStats();
                ResetTop();
            }
            else
            {
                MessageBox.Show("Failed to mark attendance.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void BtnSearchName_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchName.Text))
            {
                LoadAttendance();
                return;
            }
            dgvAttendance.DataSource = AttendanceBL.SearchByName(txtSearchName.Text.Trim());
        }

        private void BtnSearchDate_Click(object sender, EventArgs e)
        {
            dgvAttendance.DataSource = AttendanceBL.SearchByDate(dtpSearchDate.Value);
        }

        
        private void LoadAttendance()
        {
            dgvAttendance.DataSource = AttendanceBL.GetAllAttendance();
        }

        private void UpdateStats()
        {
            lblTodayCount.Text = AttendanceBL.GetTodayCount().ToString();
            lblMonthCount.Text = AttendanceBL.GetMonthlyCount().ToString();
        }

        private void ResetTop()
        {
            txtMemberID.Clear();
            lblMemberName.Text = "—";
            lblMemberStatus.Text = "—";
            _loadedMemberID = 0;
        }
    }
}