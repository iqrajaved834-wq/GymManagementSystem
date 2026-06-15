using System;
using System.Drawing;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public partial class SplashScreen : Form
    {
        private PictureBox picLogo;
        private Label lblGymName;
        private Label lblTagline;
        private Label lblLoading;
        private ProgressBar progressBar;
        private System.Windows.Forms.Timer timer;
        private Color primaryBlue = Color.FromArgb(0, 120, 215);
        private Color white = Color.White;
        private bool isOpened = false;
        private int verticalSpacing = 25;

        public SplashScreen()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.Resize += SplashScreen_Resize;
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {
            SetFormProperties();
            CreateControls();
            WireEvents();
            this.PerformLayout();
            CenterUI();
            StartTimer();
        }
        private void SplashScreen_Resize(object sender, EventArgs e)
        {
            CenterUI();
        }
        private void CenterUI()
        {
            if (picLogo == null || lblGymName == null || lblTagline == null || lblLoading == null)
                return;
            picLogo.Left = (this.ClientSize.Width - picLogo.Width) / 2;
            lblGymName.Left = (this.ClientSize.Width - lblGymName.Width) / 2;
            lblTagline.Left = (this.ClientSize.Width - lblTagline.Width) / 2;
            lblLoading.Left = (this.ClientSize.Width - lblLoading.Width) / 2;
        }
        private void SetFormProperties()
        {
            this.Size = new Size(700, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(30, 30, 30);
        }
        private void CreateControls()
        {
            CreateLogo();
            CreateGymName();
            CreateTagline();
            CreateLoading();
            CreateProgressBar();
            AddControlsToForm();
        }

        private void CreateLogo() 
        {
            picLogo = new PictureBox();
            picLogo.Image = Properties.Resources.logo_removebg_preview;
            picLogo.Size = new Size(180, 180);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = Color.Transparent;

            picLogo.Location = new Point(
                (this.ClientSize.Width - picLogo.Width) / 2,
                80
            );

            this.Controls.Add(picLogo);
        }
        private void CreateGymName()
        {
            Color darkBlue = Color.FromArgb(10, 25, 74);

            lblGymName = new Label();
            lblGymName.Text = "THE POWER FITNESS GYM";
            lblGymName.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblGymName.ForeColor = Color.White;
            lblGymName.BackColor = darkBlue;
            lblGymName.AutoSize = true;

            this.Controls.Add(lblGymName);
            lblGymName.Left = (this.ClientSize.Width - lblGymName.Width) / 2;
            lblGymName.Top = picLogo.Bottom + verticalSpacing;
        }
        private void CreateTagline()
        {
            Color darkBlue = Color.FromArgb(10, 25, 74);

            lblTagline = new Label();
            lblTagline.Text = "TRAIN HARD • STAY STRONG";
            lblTagline.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTagline.ForeColor = Color.White;
            lblTagline.BackColor = darkBlue;
            lblTagline.AutoSize = true;

            this.Controls.Add(lblTagline);

            lblTagline.Left = (this.ClientSize.Width - lblTagline.Width) / 2;
            lblTagline.Top = lblGymName.Bottom + verticalSpacing;
        }
        private void CreateLoading()
        {
            lblLoading = new Label();
            lblLoading.Text = "Loading... 0%";
            lblLoading.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblLoading.ForeColor = Color.White;
            lblLoading.BackColor = Color.FromArgb(10, 25, 74);
            lblLoading.AutoSize = true;

            this.Controls.Add(lblLoading);

            lblLoading.Left = (this.ClientSize.Width - lblLoading.Width) / 2;
            lblLoading.Top = lblTagline.Bottom + 50;
        }
        private void CreateProgressBar()
        {
            progressBar = new ProgressBar();
            progressBar.Size = new Size(400, 20);
            progressBar.Minimum = 0;
            progressBar.Maximum = 100;

            this.Controls.Add(progressBar);

            progressBar.Left = (this.ClientSize.Width - progressBar.Width) / 2;

    
            progressBar.Top = lblLoading.Bottom + 20;
        }

        private void AddControlsToForm()
        {
            this.Controls.Add(picLogo);
            this.Controls.Add(lblGymName);
            this.Controls.Add(lblTagline);
            this.Controls.Add(lblLoading);
            this.Controls.Add(progressBar);
        }

        
        private void WireEvents()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 40;
            timer.Tick += Timer_Tick;
        }

      
        private void StartTimer()
        {
            progressBar.Value = 0;
            timer.Start();
        }


        private void Timer_Tick(object sender, EventArgs e)
        {
            if (isOpened) return;

            if (progressBar.Value < 100)
            {
                progressBar.Value++;
                lblLoading.Text = $"Loading... {progressBar.Value}%";
            }
            else
            {
                isOpened = true;  
                timer.Stop();

                LoginForm login = new LoginForm();
                login.FormClosed += (s, args) => this.Close();
                login.Show();

                this.Hide();
            }
        }
    }
}