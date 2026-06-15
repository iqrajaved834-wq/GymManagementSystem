using System;
using System.Drawing;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public partial class TrainerForm : Form
    {
        private Panel topBar;

        private Button btnAdd;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;

        private Panel contentPanel;


        public TrainerForm()
        {
            InitializeComponent();

        }
        private void TrainerForm_Load(object sender, EventArgs e)
        {
            SetFormProperties();

            CreateTopBar();

            CreateContentPanel();
           


        }
        private void SetFormProperties()
        {
            this.BackColor = Color.White;
            this.Dock = DockStyle.Fill;
        }
        private void CreateTopBar()
        {
            topBar = new Panel();

            topBar.Dock = DockStyle.Top;
            topBar.Height = 80;
            topBar.BackColor = Color.White;

            this.Controls.Add(topBar);

            btnAdd = CreateButton("Add Trainer");
            btnView = CreateButton("View Trainer");
            btnUpdate = CreateButton("Update Trainer");
            btnDelete = CreateButton("Delete Trainer");

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel();

            buttonPanel.AutoSize = true;
            buttonPanel.WrapContents = false;
            buttonPanel.FlowDirection = FlowDirection.LeftToRight;
            buttonPanel.BackColor = Color.Transparent;

            buttonPanel.Controls.Add(btnAdd);
            buttonPanel.Controls.Add(btnView);
            buttonPanel.Controls.Add(btnUpdate);
            buttonPanel.Controls.Add(btnDelete);

            topBar.Controls.Add(buttonPanel);

            topBar.Resize += (s, e) =>
            {
                buttonPanel.Left = (topBar.Width - buttonPanel.Width) / 2;
                buttonPanel.Top = ((topBar.Height - buttonPanel.Height) / 2) + 20;
            };
            btnAdd.Click += BtnAdd_Click;
            btnView.Click += BtnView_Click;
            btnUpdate.Click += BtnUpdate_Click; 
            btnDelete.Click += BtnDelete_Click;
        }
        private void CreateContentPanel()
        {
            contentPanel = new Panel();

            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = Color.White;

            this.Controls.Add(contentPanel);

            contentPanel.SendToBack();
            topBar.BringToFront();
        }
        private Form activeForm;

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
            {
                activeForm.Dispose();
            }

            activeForm = childForm;

            contentPanel.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            contentPanel.Controls.Add(childForm);

            childForm.Show();
        }
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AddTrainerForm());
        }

        private void BtnView_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ViewTrainerForm());
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            OpenChildForm(new UpdateTrainerForm());
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            OpenChildForm(new DeleteTrainerForm());
        }
        private Button CreateButton(string text)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Size = new Size(180, 45);

            btn.Margin = new Padding(8);

            btn.BackColor = Color.FromArgb(30, 58, 138);
            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            return btn;
        }

       
    }
}