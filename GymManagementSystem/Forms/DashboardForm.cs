using GymManagementSystem.DL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public partial class DashboardForm : Form
    {
        private Panel sidebar;
        private Panel header;
        private Panel mainPanel;
        private Label lblGymName;
        private Label lblUser;
        private Label lblDate;
        private Label lblTime;

        private System.Windows.Forms.Timer timer;
        private string LoggedInUser;
        private string LoggedInRole;

        public DashboardForm()
        {
            InitializeComponent();
            LoggedInUser = "Admin";
            LoggedInRole = "Admin";
        }

        public DashboardForm(string username, string role)
        {
            InitializeComponent();
            LoggedInUser = username;
            LoggedInRole = role;
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            SetFormProperties();
            CreateSidebar();
            CreateHeader();
            CreateMainPanel();
            CreateDashboardCards();
            StartTimer();
        }

        private void SetFormProperties()
        {
            this.Text = "Gym Management System";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
        }

        private void CreateSidebar()
        {
            sidebar = new Panel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 250;
            sidebar.BackColor = Color.FromArgb(15, 23, 42);
            this.Controls.Add(sidebar);
            CreateSidebarButtons();
        }

        private void CreateMainPanel()
        {
            mainPanel = new Panel();
            mainPanel.Location = new Point(250, 80);
            mainPanel.Size = new Size(
                this.ClientSize.Width - 250,
                this.ClientSize.Height - 80
            );
            mainPanel.Anchor = AnchorStyles.Top |
                               AnchorStyles.Bottom |
                               AnchorStyles.Left |
                               AnchorStyles.Right;
            mainPanel.BackColor = Color.White;
            this.Controls.Add(mainPanel);
        }

        private void CreateDashboardCards()
        {
            int totalMembers = DashboardDL.GetTotalMembers();
            int activeMembers = DashboardDL.GetActiveMembers();
            decimal revenue = DashboardDL.GetMonthlyRevenue();
            int totalTrainers = DashboardDL.GetTotalTrainers();

            Panel card1 = CreateCard("Total Members", totalMembers.ToString());
            Panel card2 = CreateCard("Active Members", activeMembers.ToString());
            Panel card3 = CreateCard("Monthly Revenue", "Rs. " + revenue.ToString("N0"));
            Panel card4 = CreateCard("Total Trainers", totalTrainers.ToString());

            card1.Location = new Point(30, 30);
            card2.Location = new Point(320, 30);
            card3.Location = new Point(610, 30);
            card4.Location = new Point(900, 30);

            mainPanel.Controls.Add(card1);
            mainPanel.Controls.Add(card2);
            mainPanel.Controls.Add(card3);
            mainPanel.Controls.Add(card4);
        }

        private void CreateSidebarButtons()
        {
            string[] adminItems =
            {
                "Dashboard", "Members", "Membership Plans", "Memberships",
                "Payments", "Trainers", "Attendance", "Expenses", "Reports", "Logout"
            };

            string[] receptionistItems =
            {
                "Dashboard", "Members", "Memberships",
                "Payments", "Attendance", "Logout"
            };

            string[] trainerItems =
            {
                "Dashboard", "Members", "Attendance", "Logout"
            };

            string[] menuItems = LoggedInRole switch
            {
                "Receptionist" => receptionistItems,
                "Trainer" => trainerItems,
                _ => adminItems
            };

            for (int i = menuItems.Length - 1; i >= 0; i--)
            {
                Button btn = CreateMenuButton(menuItems[i]);
                sidebar.Controls.Add(btn);
            }
        }

        private Button CreateMenuButton(string text)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Dock = DockStyle.Top;
            btn.Height = 55;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(15, 23, 42);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.MouseEnter += MenuButton_MouseEnter;
            btn.MouseLeave += MenuButton_MouseLeave;

            if (text == "Dashboard")
                btn.Click += (s, e) => ShowDashboard();

            if (text == "Members")
                btn.Click += (s, e) => OpenFormInMainPanel(new MemberForm());

            if (text == "Trainers")
                btn.Click += (s, e) => OpenFormInMainPanel(new TrainerForm());

            if (text == "Membership Plans")
                btn.Click += (s, e) => OpenFormInMainPanel(new PlanForm());

            if (text == "Memberships")
                btn.Click += (s, e) => OpenFormInMainPanel(new MembershipForm());

            if (text == "Payments")
                btn.Click += (s, e) => OpenFormInMainPanel(new PaymentForm());

            if (text == "Attendance")
                btn.Click += (s, e) => OpenFormInMainPanel(new AttendanceForm());

            if (text == "Expenses")
                btn.Click += (s, e) => OpenFormInMainPanel(new ExpenseForm());

            if (text == "Reports")
                btn.Click += (s, e) => OpenFormInMainPanel(new ReportsForm());

            if (text == "Logout")
                btn.Click += (s, e) => Application.Exit();

            return btn;
        }

        private void ShowDashboard()
        {
            mainPanel.Controls.Clear();
            CreateDashboardCards();
        }

        private void MenuButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(37, 99, 235);
        }

        private void MenuButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(15, 23, 42);
        }

        private void CreateHeader()
        {
            header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 80;
            header.BackColor = Color.FromArgb(30, 58, 138);
            this.Controls.Add(header);
            CreateHeaderControls();
        }

        private void OpenFormInMainPanel(Form form)
        {
            mainPanel.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(form);
            form.Show();
        }

        private void CreateHeaderControls()
        {
            lblGymName = new Label();
            lblUser = new Label();
            lblDate = new Label();
            lblTime = new Label();

            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            lblGymName.Text = "THE POWER FITNESS GYM";
            lblGymName.ForeColor = Color.White;
            lblGymName.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblGymName.AutoSize = true;
            lblGymName.Location = new Point(20, 20);

            lblUser.Text = "Welcome, " + LoggedInUser + " (" + LoggedInRole + ")";
            lblUser.ForeColor = Color.White;
            lblUser.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblUser.AutoSize = true;
            lblUser.Location = new Point(header.Width - 300, 15);

            lblDate.ForeColor = Color.White;
            lblDate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDate.AutoSize = true;
            lblDate.Location = new Point(header.Width - 250, 45);

            lblTime.ForeColor = Color.White;
            lblTime.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTime.AutoSize = true;
            lblTime.Location = new Point(header.Width - 120, 45);

            header.Controls.Add(lblGymName);
            header.Controls.Add(lblUser);
            header.Controls.Add(lblDate);
            header.Controls.Add(lblTime);
        }

        private Panel CreateCard(string title, string value)
        {
            Panel card = new Panel();
            card.Size = new Size(250, 120);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.BackColor = Color.White;

            Label lblTitle = new Label();
            Label lblValue = new Label();

            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 58, 138);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(15, 20);

            lblValue.Text = value;
            lblValue.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblValue.ForeColor = Color.Black;
            lblValue.AutoSize = true;
            lblValue.Location = new Point(15, 55);

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);

            return card;
        }

        private void StartTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("dd MMM yyyy");
            lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }
    }
}