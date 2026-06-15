using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using GymManagementSystem.BL;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    public partial class PaymentForm : Form
    {
        
        private TextBox txtMembershipID;
        private Label lblMemberName, lblPlanName, lblPlanPrice;
        private Button btnLoad;

     
        private TextBox txtAmount;
        private ComboBox cmbPaymentMethod, cmbStatus;
        private DateTimePicker dtpPaymentDate;

        
        private Button btnReceive, btnClear, btnPrint;

    
        private DataGridView dgvPayments;

      
        private string _invoiceMember = "";
        private string _invoicePlan = "";
        private string _invoiceAmount = "";
        private string _invoiceMethod = "";
        private string _invoiceStatus = "";
        private string _invoiceDate = "";

        public PaymentForm()
        {
            InitializeComponent();
            this.Load += PaymentForm_Load;
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            CreateUI();
            LoadPayments();
        }

        private void CreateUI()
        {
            this.Controls.Clear();
            this.Text = "Payments";
            this.Size = new Size(1100, 780);
            this.BackColor = Color.White;

       
            Label lblHeading = new Label
            {
                Text = "Receive Payment",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(30, 15),
                AutoSize = true
            };

            
            Panel leftPanel = new Panel
            {
                Location = new Point(30, 55),
                Size = new Size(480, 220),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.AliceBlue
            };

            Label lblLeftTitle = new Label
            {
                Text = "Membership Information",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(10, 10),
                AutoSize = true
            };

            Label lblIDCaption = new Label
            {
                Text = "Membership ID:",
                Location = new Point(10, 45),
                AutoSize = true
            };
            txtMembershipID = new TextBox
            {
                Location = new Point(130, 42),
                Width = 120,
                PlaceholderText = "e.g. 1"
            };
            btnLoad = new Button
            {
                Text = "Load",
                Location = new Point(265, 40),
                Size = new Size(70, 26),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLoad.Click += BtnLoad_Click;

            Label lblNameCaption = new Label
            {
                Text = "Member Name:",
                Location = new Point(10, 85),
                AutoSize = true
            };
            lblMemberName = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                Location = new Point(130, 85),
                AutoSize = true
            };

            Label lblPlanCaption = new Label
            {
                Text = "Plan:",
                Location = new Point(10, 120),
                AutoSize = true
            };
            lblPlanName = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                Location = new Point(130, 120),
                AutoSize = true
            };

            Label lblPriceCaption = new Label
            {
                Text = "Plan Fee (Rs):",
                Location = new Point(10, 155),
                AutoSize = true
            };
            lblPlanPrice = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                Location = new Point(130, 155),
                AutoSize = true
            };

            leftPanel.Controls.Add(lblLeftTitle);
            leftPanel.Controls.Add(lblIDCaption);
            leftPanel.Controls.Add(txtMembershipID);
            leftPanel.Controls.Add(btnLoad);
            leftPanel.Controls.Add(lblNameCaption);
            leftPanel.Controls.Add(lblMemberName);
            leftPanel.Controls.Add(lblPlanCaption);
            leftPanel.Controls.Add(lblPlanName);
            leftPanel.Controls.Add(lblPriceCaption);
            leftPanel.Controls.Add(lblPlanPrice);

           
            Panel rightPanel = new Panel
            {
                Location = new Point(540, 55),
                Size = new Size(500, 220),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.AliceBlue
            };

            Label lblRightTitle = new Label
            {
                Text = "Payment Information",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(10, 10),
                AutoSize = true
            };

            Label lblAmountCaption = new Label
            {
                Text = "Amount (Rs):",
                Location = new Point(10, 45),
                AutoSize = true
            };
            txtAmount = new TextBox
            {
                Location = new Point(150, 42),
                Width = 160,
                PlaceholderText = "Enter amount"
            };

            Label lblMethodCaption = new Label
            {
                Text = "Payment Method:",
                Location = new Point(10, 85),
                AutoSize = true
            };
            cmbPaymentMethod = new ComboBox
            {
                Location = new Point(150, 82),
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPaymentMethod.Items.AddRange(new string[] { "Cash", "Card", "EasyPaisa", "JazzCash" });
            cmbPaymentMethod.SelectedIndex = 0;

            Label lblDateCaption = new Label
            {
                Text = "Payment Date:",
                Location = new Point(10, 125),
                AutoSize = true
            };
            dtpPaymentDate = new DateTimePicker
            {
                Location = new Point(150, 122),
                Width = 160,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            Label lblStatusCaption = new Label
            {
                Text = "Status:",
                Location = new Point(10, 162),
                AutoSize = true
            };
            cmbStatus = new ComboBox
            {
                Location = new Point(150, 159),
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new string[] { "Paid", "Pending", "Partial" });
            cmbStatus.SelectedIndex = 0;

            rightPanel.Controls.Add(lblRightTitle);
            rightPanel.Controls.Add(lblAmountCaption);
            rightPanel.Controls.Add(txtAmount);
            rightPanel.Controls.Add(lblMethodCaption);
            rightPanel.Controls.Add(cmbPaymentMethod);
            rightPanel.Controls.Add(lblDateCaption);
            rightPanel.Controls.Add(dtpPaymentDate);
            rightPanel.Controls.Add(lblStatusCaption);
            rightPanel.Controls.Add(cmbStatus);

            
            btnReceive = new Button
            {
                Text = "✔ Receive Payment",
                Location = new Point(30, 295),
                Size = new Size(160, 35),
                BackColor = Color.DarkGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnReceive.Click += BtnReceive_Click;

            btnClear = new Button
            {
                Text = "✖ Clear",
                Location = new Point(210, 295),
                Size = new Size(120, 35),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnClear.Click += BtnClear_Click;

            btnPrint = new Button
            {
                Text = "🖨 Print Invoice",
                Location = new Point(350, 295),
                Size = new Size(140, 35),
                BackColor = Color.DarkBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnPrint.Click += BtnPrint_Click;

            
            Label lblHistory = new Label
            {
                Text = "Payment History",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(30, 350),
                AutoSize = true
            };

            dgvPayments = new DataGridView
            {
                Location = new Point(30, 375),
                Size = new Size(1020, 340),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

           
            this.Controls.Add(lblHeading);
            this.Controls.Add(leftPanel);
            this.Controls.Add(rightPanel);
            this.Controls.Add(btnReceive);
            this.Controls.Add(btnClear);
            this.Controls.Add(btnPrint);
            this.Controls.Add(lblHistory);
            this.Controls.Add(dgvPayments);
        }

        
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMembershipID.Text, out int id))
            {
                MessageBox.Show("Please enter a valid Membership ID.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = PaymentBL.GetMembershipInfo(id);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No membership found with that ID.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ClearLeft();
                return;
            }

            DataRow row = dt.Rows[0];
            lblMemberName.Text = row["FullName"].ToString();
            lblPlanName.Text = row["PlanName"].ToString();
            lblPlanPrice.Text = "Rs " + row["Price"].ToString();

            
            txtAmount.Text = row["Price"].ToString();
        }

        
        private void BtnReceive_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMembershipID.Text, out int membershipID))
            {
                MessageBox.Show("Please load a valid Membership first.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lblMemberName.Text == "—")
            {
                MessageBox.Show("Please click Load to fetch membership info.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PaymentModel payment = new PaymentModel
            {
                MembershipID = membershipID,
                Amount = amount,
                PaymentDate = dtpPaymentDate.Value,
                PaymentMethod = cmbPaymentMethod.SelectedItem.ToString(),
                Status = cmbStatus.SelectedItem.ToString()
            };

            bool result = PaymentBL.AddPayment(payment);

            if (result)
            {
                
                _invoiceMember = lblMemberName.Text;
                _invoicePlan = lblPlanName.Text;
                _invoiceAmount = "Rs " + amount.ToString("N2");
                _invoiceMethod = payment.PaymentMethod;
                _invoiceStatus = payment.Status;
                _invoiceDate = dtpPaymentDate.Value.ToString("dd-MMM-yyyy");

                MessageBox.Show(
                    $"Payment received successfully!\n\n" +
                    $"Member : {_invoiceMember}\n" +
                    $"Plan   : {_invoicePlan}\n" +
                    $"Amount : {_invoiceAmount}\n" +
                    $"Method : {_invoiceMethod}\n" +
                    $"Status : {_invoiceStatus}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadPayments();
                ClearAll();
            }
            else
            {
                MessageBox.Show("Failed to save payment.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (_invoiceMember == "")
            {
                MessageBox.Show("No payment received yet. Receive a payment first, then print.",
                    "No Invoice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                Graphics g = ev.Graphics;
                Font titleF = new Font("Segoe UI", 14, FontStyle.Bold);
                Font headF = new Font("Segoe UI", 10, FontStyle.Bold);
                Font bodyF = new Font("Segoe UI", 10);
                Brush black = Brushes.Black;
                Brush blue = Brushes.DarkBlue;
                int x = 80, y = 60;

                g.DrawString("GYM MANAGEMENT SYSTEM", titleF, blue, x, y); y += 30;
                g.DrawString("Payment Invoice", headF, black, x, y); y += 20;
                g.DrawLine(Pens.DarkBlue, x, y, x + 400, y); y += 15;

                g.DrawString($"Member       : {_invoiceMember}", bodyF, black, x, y); y += 22;
                g.DrawString($"Plan         : {_invoicePlan}", bodyF, black, x, y); y += 22;
                g.DrawString($"Amount       : {_invoiceAmount}", bodyF, black, x, y); y += 22;
                g.DrawString($"Method       : {_invoiceMethod}", bodyF, black, x, y); y += 22;
                g.DrawString($"Date         : {_invoiceDate}", bodyF, black, x, y); y += 22;
                g.DrawString($"Status       : {_invoiceStatus}", bodyF, black, x, y); y += 30;

                g.DrawLine(Pens.DarkBlue, x, y, x + 400, y); y += 15;
                g.DrawString("Thank you for choosing our Gym!", bodyF, blue, x, y);
            };

            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = pd,
                Width = 700,
                Height = 500
            };
            preview.ShowDialog();
        }

        
        private void LoadPayments()
        {
            dgvPayments.DataSource = PaymentBL.GetAllPayments();
        }

        
        private void BtnClear_Click(object sender, EventArgs e) => ClearAll();

        private void ClearAll()
        {
            txtMembershipID.Clear();
            txtAmount.Clear();
            cmbPaymentMethod.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            dtpPaymentDate.Value = DateTime.Today;
            ClearLeft();
        }

        private void ClearLeft()
        {
            lblMemberName.Text = "—";
            lblPlanName.Text = "—";
            lblPlanPrice.Text = "—";
        }
    }
}