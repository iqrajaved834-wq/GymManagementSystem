using System;
using System.Data;
using Microsoft.Data.SqlClient;
using GymManagementSystem.Models;

namespace GymManagementSystem.DL
{
    public class PlanDL
    {
      
        public static bool AddPlan(PlanModel plan)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"INSERT INTO dbo.Plans
                                (PlanName, DurationMonths, Price, Description)
                                VALUES (@PlanName, @DurationMonths, @Price, @Description)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PlanName", plan.PlanName);
                cmd.Parameters.AddWithValue("@DurationMonths", plan.DurationMonths);
                cmd.Parameters.AddWithValue("@Price", plan.Price);
                cmd.Parameters.AddWithValue("@Description", plan.Description);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

  
        public static DataTable GetAllPlans()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = "SELECT * FROM dbo.Plans";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();

                da.Fill(dt);
                return dt;
            }
        }

        
        public static bool UpdatePlan(PlanModel plan)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"UPDATE dbo.Plans
                                SET PlanName=@PlanName,
                                    DurationMonths=@DurationMonths,
                                    Price=@Price,
                                    Description=@Description
                                WHERE PlanID=@PlanID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PlanID", plan.PlanID);
                cmd.Parameters.AddWithValue("@PlanName", plan.PlanName);
                cmd.Parameters.AddWithValue("@DurationMonths", plan.DurationMonths);
                cmd.Parameters.AddWithValue("@Price", plan.Price);
                cmd.Parameters.AddWithValue("@Description", plan.Description);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

      
        public static bool DeletePlan(int id)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = "DELETE FROM dbo.Plans WHERE PlanID=@PlanID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PlanID", id);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}