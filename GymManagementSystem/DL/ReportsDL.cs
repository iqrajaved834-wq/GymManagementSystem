using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace GymManagementSystem.DL
{
    public class ReportsDL
    {
        
        public static DataTable GetMembersReport(string search = "")
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = string.IsNullOrWhiteSpace(search)
                    ? "SELECT * FROM dbo.Members ORDER BY JoinDate DESC"
                    : @"SELECT * FROM dbo.Members
                        WHERE FullName LIKE '%'+@S+'%' OR CNIC LIKE '%'+@S+'%'
                        ORDER BY JoinDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@S", search);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        
        public static DataTable GetAttendanceReport(DateTime from, DateTime to)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT a.AttendanceID, m.FullName,
                                        a.AttendanceDate,
                                        CONVERT(VARCHAR, a.AttendanceTime, 108) AS AttendanceTime
                                 FROM dbo.Attendance a
                                 INNER JOIN dbo.Members m ON a.MemberID = m.MemberID
                                 WHERE a.AttendanceDate BETWEEN @From AND @To
                                 ORDER BY a.AttendanceDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To", to.Date);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

   
        public static DataTable GetPaymentsReport(string status = "All")
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = status == "All"
                    ? @"SELECT p.PaymentID, mb.FullName, p.Amount,
                               p.PaymentMethod, p.PaymentDate, p.Status
                        FROM dbo.Payments p
                        INNER JOIN dbo.Memberships m  ON p.MembershipID = m.MembershipID
                        INNER JOIN dbo.Members     mb ON m.MemberID     = mb.MemberID
                        ORDER BY p.PaymentDate DESC"
                    : @"SELECT p.PaymentID, mb.FullName, p.Amount,
                               p.PaymentMethod, p.PaymentDate, p.Status
                        FROM dbo.Payments p
                        INNER JOIN dbo.Memberships m  ON p.MembershipID = m.MembershipID
                        INNER JOIN dbo.Members     mb ON m.MemberID     = mb.MemberID
                        WHERE p.Status = @Status
                        ORDER BY p.PaymentDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                if (status != "All")
                    cmd.Parameters.AddWithValue("@Status", status);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static decimal GetTotalRevenue(string status = "Paid")
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string q = status == "All"
                    ? "SELECT ISNULL(SUM(Amount),0) FROM dbo.Payments"
                    : "SELECT ISNULL(SUM(Amount),0) FROM dbo.Payments WHERE Status=@S";
                SqlCommand cmd = new SqlCommand(q, con);
                if (status != "All") cmd.Parameters.AddWithValue("@S", status);
                con.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }

        
        public static DataTable GetExpensesReport(DateTime from, DateTime to, string type = "All")
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = type == "All"
                    ? @"SELECT * FROM dbo.Expenses
                        WHERE ExpenseDate BETWEEN @From AND @To
                        ORDER BY ExpenseDate DESC"
                    : @"SELECT * FROM dbo.Expenses
                        WHERE ExpenseDate BETWEEN @From AND @To
                        AND   ExpenseType = @Type
                        ORDER BY ExpenseDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To", to.Date);
                if (type != "All") cmd.Parameters.AddWithValue("@Type", type);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static decimal GetTotalExpenses()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(SUM(Amount),0) FROM dbo.Expenses", con);
                con.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }
    }
}