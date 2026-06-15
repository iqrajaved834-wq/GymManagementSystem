using System;
using System.Data;
using Microsoft.Data.SqlClient;
using GymManagementSystem.Models;

namespace GymManagementSystem.DL
{
    public class PaymentDL
    {
        public static bool AddPayment(PaymentModel p)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"INSERT INTO dbo.Payments 
                                 (MembershipID, Amount, PaymentDate, PaymentMethod, Status)
                                 VALUES (@MembershipID, @Amount, GETDATE(), @PaymentMethod, @Status)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MembershipID", p.MembershipID);
                cmd.Parameters.AddWithValue("@Amount", p.Amount);
                cmd.Parameters.AddWithValue("@PaymentMethod", p.PaymentMethod);
                cmd.Parameters.AddWithValue("@Status", p.Status);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Load membership info by MembershipID for left panel auto-fill
        public static DataTable GetMembershipInfo(int membershipID)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT 
                                    ms.MembershipID,
                                    mb.FullName,
                                    p.PlanName,
                                    p.Price
                                 FROM dbo.Memberships ms
                                 JOIN dbo.Members mb ON ms.MemberID = mb.MemberID
                                 JOIN dbo.Plans   p  ON ms.PlanID   = p.PlanID
                                 WHERE ms.MembershipID = @MembershipID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MembershipID", membershipID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable GetAllPayments()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT
                                    p.PaymentID,
                                    m.MembershipID,
                                    mb.FullName,
                                    p.Amount,
                                    p.PaymentMethod,
                                    CONVERT(VARCHAR, p.PaymentDate, 120) AS PaymentDate,
                                    p.Status
                                 FROM dbo.Payments p
                                 INNER JOIN dbo.Memberships m  ON p.MembershipID = m.MembershipID
                                 INNER JOIN dbo.Members     mb ON m.MemberID     = mb.MemberID
                                 ORDER BY p.PaymentID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}