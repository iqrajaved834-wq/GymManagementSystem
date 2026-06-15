using GymManagementSystem.BL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public partial class DeleteTrainerForm : Form
    {
        private Panel centerPanel;
        private TextBox txtMemberID;
        private Button btnDelete;
        private Button btnBack;
       


        public DeleteTrainerForm()
        {
            InitializeComponent();
            this.Load += DeleteTrainerForm_Load;
        }

        private void DeleteTrainerForm_Load(object sender, EventArgs e)
        {
            CreateCenterPanel();
            
           

            Label heading = new Label();
            heading.Text = "DELETE Trainer";
            heading.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            heading.ForeColor = Color.DarkBlue;
            heading.Location = new Point(20, 20);
            heading.AutoSize = true;

            centerPanel.Controls.Add(heading);

            Label lblID = new Label();
            lblID.Text = "Trainer ID";
            lblID.Location = new Point(300, 180);
            lblID.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            txtMemberID = new TextBox();
            txtMemberID.Location = new Point(300, 220);
            txtMemberID.Size = new Size(300, 35);

            centerPanel.Controls.Add(lblID);
            centerPanel.Controls.Add(txtMemberID);

            btnDelete = new Button();
            btnDelete.Text = "DELETE";
            btnDelete.Size = new Size(220, 50);
            btnDelete.Location = new Point(340, 320);
            btnDelete.BackColor = Color.Red;
            btnDelete.ForeColor = Color.White;
            btnDelete.Click += BtnDelete_Click;

            centerPanel.Controls.Add(btnDelete);

            btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Size = new Size(220, 50);
            btnBack.Location = new Point(340, 390);
            btnBack.BackColor = Color.FromArgb(30, 58, 138);
            btnBack.ForeColor = Color.White;
            btnBack.Click += (s, e) => this.Close();

            centerPanel.Controls.Add(btnBack);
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
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txtMemberID.Text);

                TrainerBL.DeleteTrainer(id);

                MessageBox.Show("Deleted Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}