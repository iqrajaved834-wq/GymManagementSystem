using GymManagementSystem.BL;
using GymManagementSystem.Models;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public partial class UpdateTrainerForm : Form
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

        // NEW FIELDS
        private TextBox txtSpecialization;
        private TextBox txtSalary;

        private Button btnLoad;
        private Button btnUpdate;
        private Button btnBack;

        public UpdateTrainerForm()
        {
            InitializeComponent();
            this.Load += UpdateTrainerForm_Load;
        }

        private void UpdateTrainerForm_Load(object sender, EventArgs e)
        {
            CreateCenterPanel();
            CreateUI();
        }

        private void CreateCenterPanel()
        {
            centerPanel = new Panel();

            
            centerPanel.BackColor = Color.White;
            centerPanel.Size = new Size(900, 650);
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
            heading.Text = "UPDATE Trainer";
            heading.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            heading.ForeColor = Color.DarkBlue;
            heading.Location = new Point(20, 20);
            heading.AutoSize = true;
            centerPanel.Controls.Add(heading);

            Label lblID = new Label() { Text = "Trainer ID", Location = new Point(100, 90) };

            txtMemberID = new TextBox()
            {
                Location = new Point(100, 120),
                Size = new Size(200, 35)
            };

            btnLoad = new Button()
            {
                Text = "Load",
                Location = new Point(320, 120),
                Size = new Size(100, 35)
            };
            btnLoad.Click += BtnLoad_Click;

            centerPanel.Controls.Add(lblID);
            centerPanel.Controls.Add(txtMemberID);
            centerPanel.Controls.Add(btnLoad);

            CreateControls();

            btnUpdate = new Button()
            {
                Text = "UPDATE Trainer",
                Size = new Size(220, 50),
                Location = new Point(300, 470),
                BackColor = Color.FromArgb(30, 58, 138),
                ForeColor = Color.White
            };
            btnUpdate.Click += BtnUpdate_Click;

            centerPanel.Controls.Add(btnUpdate);

            btnBack = new Button()
            {
                Text = "Back",
                Size = new Size(220, 50),
                Location = new Point(300, 530),
                BackColor = Color.FromArgb(30, 58, 138),
                ForeColor = Color.White
            };
            btnBack.Click += (s, e) => this.Close();

            centerPanel.Controls.Add(btnBack);
        }

        private void CreateControls()
        {
            int leftX = 80;
            int rightX = 450;

            int boxWidth = 250;

            
            int row1 = 170;
            int row2 = 220;
            int row3 = 270;
            int row4 = 320;

            
            centerPanel.Controls.Add(new Label()
            {
                Text = "Name",
                Location = new Point(leftX, row1),
                AutoSize = true
            });

            txtName = new TextBox()
            {
                Location = new Point(leftX, row1 + 15),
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
                Location = new Point(leftX, row2 + 15),
                Width = boxWidth
            };

        
            centerPanel.Controls.Add(new Label()
            {
                Text = "Gender",
                Location = new Point(leftX, row3),
                AutoSize = true
            });

            cmbGender = new ComboBox()
            {
                Location = new Point(leftX, row3 + 15),
                Width = boxWidth
            };

            cmbGender.Items.AddRange(new string[] { "Male", "Female" });

       
            centerPanel.Controls.Add(new Label()
            {
                Text = "Date Of Birth",
                Location = new Point(leftX, row4),
                AutoSize = true
            });

            dtDOB = new DateTimePicker()
            {
                Location = new Point(leftX, row4 + 15),
                Width = boxWidth
            };

           
            centerPanel.Controls.Add(new Label()
            {
                Text = "Phone",
                Location = new Point(rightX, row1),
                AutoSize = true
            });

            txtPhone = new TextBox()
            {
                Location = new Point(rightX, row1 + 15),
                Width = boxWidth
            };

            
            centerPanel.Controls.Add(new Label()
            {
                Text = "Email",
                Location = new Point(rightX, row2),
                AutoSize = true
            });

            txtEmail = new TextBox()
            {
                Location = new Point(rightX, row2 + 15),
                Width = boxWidth
            };

       
            centerPanel.Controls.Add(new Label()
            {
                Text = "Address",
                Location = new Point(rightX, row3),
                AutoSize = true
            });

            txtAddress = new TextBox()
            {
                Location = new Point(rightX, row3 + 15),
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
                Location = new Point(rightX, row4 + 15),
                Width = boxWidth
            };

            
            centerPanel.Controls.Add(new Label()
            {
                Text = "Specialization",
                Location = new Point(leftX, 390),
                AutoSize = true
            });

            txtSpecialization = new TextBox()
            {
                Location = new Point(leftX, 405),
                Width = boxWidth
            };

         
            centerPanel.Controls.Add(new Label()
            {
                Text = "Salary",
                Location = new Point(rightX, 390),
                AutoSize = true
            });

            txtSalary = new TextBox()
            {
                Location = new Point(rightX, 405),
                Width = boxWidth
            };

            centerPanel.Controls.Add(txtName);
            centerPanel.Controls.Add(txtCNIC);
            centerPanel.Controls.Add(cmbGender);
            centerPanel.Controls.Add(dtDOB);

            centerPanel.Controls.Add(txtPhone);
            centerPanel.Controls.Add(txtEmail);
            centerPanel.Controls.Add(txtAddress);
            centerPanel.Controls.Add(dtJoinDate);

            centerPanel.Controls.Add(txtSpecialization);
            centerPanel.Controls.Add(txtSalary);
        }
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txtMemberID.Text);

                DataRow row = MemberBL.GetMemberById(id);

                if (row == null)
                {
                    MessageBox.Show("Trainer not found");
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

                // NEW FIELDS
                txtSpecialization.Text = row["Specialization"].ToString();
                txtSalary.Text = row["Salary"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            Trainer m = new Trainer();

            m.TrainerID = Convert.ToInt32(txtMemberID.Text);
            m.FullName = txtName.Text;
            m.CNIC = txtCNIC.Text;
            m.Gender = cmbGender.Text;
            m.DOB = dtDOB.Value;
            m.Phone = txtPhone.Text;
            m.Email = txtEmail.Text;
            m.Address = txtAddress.Text;

            // NEW FIELD
            m.Specialization = txtSpecialization.Text;

            if (!decimal.TryParse(txtSalary.Text, out decimal salary))
            {
                MessageBox.Show("Enter valid salary");
                return;
            }
            m.Salary = salary;

            m.JoinDate = dtJoinDate.Value;

            TrainerBL.UpdateTrainer(m);

            MessageBox.Show("Trainer updated successfully");
        }
    }
}