using System;
using System.Data;
using Microsoft.Data.SqlClient;
using GymManagementSystem.Models;

namespace GymManagementSystem.DL
{
    public class ExpenseDL
    {
        public static bool AddExpense(ExpenseModel e)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"INSERT INTO dbo.Expenses (ExpenseType, Amount, ExpenseDate, Description)
                                 VALUES (@ExpenseType, @Amount, @ExpenseDate, @Description)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ExpenseType", e.ExpenseType);
                cmd.Parameters.AddWithValue("@Amount", e.Amount);
                cmd.Parameters.AddWithValue("@ExpenseDate", e.ExpenseDate.Date);
                cmd.Parameters.AddWithValue("@Description", e.Description ?? "");
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static DataTable GetAllExpenses()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = "SELECT * FROM dbo.Expenses ORDER BY ExpenseDate DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static bool UpdateExpense(ExpenseModel e)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"UPDATE dbo.Expenses
                                 SET ExpenseType  = @ExpenseType,
                                     Amount       = @Amount,
                                     ExpenseDate  = @ExpenseDate,
                                     Description  = @Description
                                 WHERE ExpenseID  = @ExpenseID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ExpenseID", e.ExpenseID);
                cmd.Parameters.AddWithValue("@ExpenseType", e.ExpenseType);
                cmd.Parameters.AddWithValue("@Amount", e.Amount);
                cmd.Parameters.AddWithValue("@ExpenseDate", e.ExpenseDate.Date);
                cmd.Parameters.AddWithValue("@Description", e.Description ?? "");
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool DeleteExpense(int id)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = "DELETE FROM dbo.Expenses WHERE ExpenseID = @ExpenseID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ExpenseID", id);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static DataTable SearchByType(string type)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT * FROM dbo.Expenses
                                 WHERE ExpenseType LIKE '%' + @Type + '%'
                                 ORDER BY ExpenseDate DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Type", type);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable SearchByDate(DateTime date)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT * FROM dbo.Expenses
                                 WHERE ExpenseDate = @Date
                                 ORDER BY ExpenseID DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Date", date.Date);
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
                string query = "SELECT ISNULL(SUM(Amount),0) FROM dbo.Expenses";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }

        public static decimal GetMonthlyExpenses()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT ISNULL(SUM(Amount),0) FROM dbo.Expenses
                                 WHERE MONTH(ExpenseDate) = MONTH(GETDATE())
                                 AND   YEAR(ExpenseDate)  = YEAR(GETDATE())";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }
    }
}