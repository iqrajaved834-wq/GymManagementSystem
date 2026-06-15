using System.Data;
using Microsoft.Data.SqlClient;

namespace GymManagementSystem.DL
{
    public class DashboardDL
    {
        public static int GetTotalMembers()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Members", con);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static int GetTotalTrainers()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Trainers", con);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static int GetActiveMembers()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Memberships WHERE Status = 'Active'", con);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static int GetTodayAttendance()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Attendance WHERE AttendanceDate = CAST(GETDATE() AS DATE)", con);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static decimal GetMonthlyRevenue()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT ISNULL(SUM(Amount),0) FROM dbo.Payments
                      WHERE MONTH(PaymentDate)=MONTH(GETDATE())
                      AND   YEAR(PaymentDate) =YEAR(GETDATE())
                      AND   Status='Paid'", con);
                con.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }

        public static decimal GetMonthlyExpenses()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT ISNULL(SUM(Amount),0) FROM dbo.Expenses
                      WHERE MONTH(ExpenseDate)=MONTH(GETDATE())
                      AND   YEAR(ExpenseDate) =YEAR(GETDATE())", con);
                con.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }

        public static int GetExpiringThisMonth()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT COUNT(*) FROM dbo.Memberships
                      WHERE MONTH(EndDate)=MONTH(GETDATE())
                      AND   YEAR(EndDate) =YEAR(GETDATE())
                      AND   Status='Active'", con);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static int GetPendingPayments()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Payments WHERE Status='Pending'", con);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}