using GymManagementSystem.BL;
using GymManagementSystem.Models;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public partial class UpdateMemberForm : Form
    {
        private Panel centerPanel;

        private TextBox txtMemberID;
        private TextBox txtName;
        private TextBox txtCNIC;
        private ComboBox cmbGender;
        private DateTimePicker dtDOB;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private DateTimePicker dtJoinDate;

        private Button btnLoad;
        private Button btnUpdate;
        private Button btnBack;

        public UpdateMemberForm()
        {
            InitializeComponent();
            this.Load += UpdateMemberForm_Load;
        }

        private void UpdateMemberForm_Load(object sender, EventArgs e)
        {
            CreateCenterPanel();
            CreateUI();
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


        private void CreateUI()
        {
           

            Label heading = new Label();
            heading.Text = "UPDATE MEMBER";
            heading.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            heading.ForeColor = Color.DarkBlue;
            heading.Location = new Point(20, 20);
            heading.AutoSize = true;
            centerPanel.Controls.Add(heading);

            Label lblID = new Label();
            lblID.Text = "Member ID";
            lblID.Location = new Point(100, 90);

            txtMemberID = new TextBox();
            txtMemberID.Location = new Point(100, 120);
            txtMemberID.Size = new Size(200, 35);

            btnLoad = new Button();
            btnLoad.Text = "Load";
            btnLoad.Location = new Point(320, 120);
            btnLoad.Size = new Size(100, 35);
            btnLoad.Click += BtnLoad_Click;

            centerPanel.Controls.Add(lblID);
            centerPanel.Controls.Add(txtMemberID);
            centerPanel.Controls.Add(btnLoad);

            CreateControls();

            btnUpdate = new Button();
            btnUpdate.Text = "UPDATE MEMBER";
            btnUpdate.Size = new Size(220, 50);
            btnUpdate.Location = new Point(350, 470);
            btnUpdate.BackColor = Color.FromArgb(30, 58, 138);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Click += BtnUpdate_Click;

            centerPanel.Controls.Add(btnUpdate);

            btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Size = new Size(220, 50);
            btnBack.Location = new Point(350, 540);
            btnBack.BackColor = Color.FromArgb(30, 58, 138);
            btnBack.ForeColor = Color.White;
            btnBack.Click += (s, e) => this.Close();

            centerPanel.Controls.Add(btnBack);
        }

        private void CreateControls()
        {
            int leftX = 80;
            int rightX = 500;

            int labelGap = 20;
            int boxWidth = 320;

            int row1 = 180;
            int row2 = 250;
            int row3 = 320;
            int row4 = 390;

           
            centerPanel.Controls.Add(new Label()
            {
                Text = "Full Name",
                Location = new Point(leftX, row1),
                AutoSize = true
            });

            txtName = new TextBox()
            {
                Location = new Point(leftX, row1 + labelGap),
                Width = boxWidth
            };

        
            centerPanel.Controls.Add(new Label()
            {
                Text = "CNIC",
                Location = new Point(leftX, row2),
                AutoSize = true
            });

            txtCNIC = new TextBox()
            {
                Location = new Point(leftX, row2 + labelGap),
                Width = boxWidth
            };

            // GENDER
            centerPanel.Controls.Add(new Label()
            {
                Text = "Gender",
                Location = new Point(leftX, row3),
                AutoSize = true
            });

            cmbGender = new ComboBox()
            {
                Location = new Point(leftX, row3 + labelGap),
                Width = boxWidth
            };

            cmbGender.Items.AddRange(new string[] { "Male", "Female" });

     
            centerPanel.Controls.Add(new Label()
            {
                Text = "Address",
                Location = new Point(leftX, row4),
                AutoSize = true
            });

            txtAddress = new TextBox()
            {
                Location = new Point(leftX, row4 + labelGap),
                Width = boxWidth
            };

          
            centerPanel.Controls.Add(new Label()
            {
                Text = "Date of Birth",
                Location = new Point(rightX, row1),
                AutoSize = true
            });

            dtDOB = new DateTimePicker()
            {
                Location = new Point(rightX, row1 + labelGap),
                Width = boxWidth
            };

          
            centerPanel.Controls.Add(new Label()
            {
                Text = "Phone",
                Location = new Point(rightX, row2),
                AutoSize = true
            });

            txtPhone = new TextBox()
            {
                Location = new Point(rightX, row2 + labelGap),
                Width = boxWidth
            };

       
            centerPanel.Controls.Add(new Label()
            {
                Text = "Email",
                Location = new Point(rightX, row3),
                AutoSize = true
            });

            txtEmail = new TextBox()
            {
                Location = new Point(rightX, row3 + labelGap),
                Width = boxWidth
            };

          
            centerPanel.Controls.Add(new Label()
            {
                Text = "Join Date",
                Location = new Point(rightX, row4),
                AutoSize = true
            });

            dtJoinDate = new DateTimePicker()
            {
                Location = new Point(rightX, row4 + labelGap),
                Width = boxWidth
            };

            
            centerPanel.Controls.Add(txtName);
            centerPanel.Controls.Add(txtCNIC);
            centerPanel.Controls.Add(cmbGender);
            centerPanel.Controls.Add(txtAddress);

            centerPanel.Controls.Add(dtDOB);
            centerPanel.Controls.Add(txtPhone);
            centerPanel.Controls.Add(txtEmail);
            centerPanel.Controls.Add(dtJoinDate);
        }
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txtMemberID.Text);

                DataRow row = MemberBL.GetMemberById(id);

                if (row == null)
                {
                    MessageBox.Show("Member not found");
                    return;
                }

                txtName.Text = row["FullName"].ToString();
                txtCNIC.Text = row["CNIC"].ToString();
                cmbGender.Text = row["Gender"].ToString();
                dtDOB.Value = Convert.ToDateTime(row["DOB"]);
                txtPhone.Text = row["Phone"].ToString();
                txtEmail.Text = row["Email"].ToString();
                txtAddress.Text = row["Address"].ToString();
                dtJoinDate.Value = Convert.ToDateTime(row["JoinDate"]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            Member m = new Member();

            m.MemberID = Convert.ToInt32(txtMemberID.Text);
            m.FullName = txtName.Text;
            m.CNIC = txtCNIC.Text;
            m.Gender = cmbGender.Text;
            m.DOB = dtDOB.Value;
            m.Phone = txtPhone.Text;
            m.Email = txtEmail.Text;
            m.Address = txtAddress.Text;
            m.JoinDate = dtJoinDate.Value;

            MemberBL.UpdateMember(m);

            MessageBox.Show("Member updated successfully");
        }
    }
}