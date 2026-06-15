using System;
using System.Data;
using Microsoft.Data.SqlClient;
using GymManagementSystem.Models;

namespace GymManagementSystem.DL
{
    public class MembershipDL
    {
        public static bool AssignMembership(MembershipModel m)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"INSERT INTO dbo.Memberships 
                                 (MemberID, PlanID, StartDate, EndDate, Status)
                                 VALUES (@MemberID, @PlanID, @StartDate, @EndDate, @Status)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MemberID", m.MemberID);
                cmd.Parameters.AddWithValue("@PlanID", m.PlanID);
                cmd.Parameters.AddWithValue("@StartDate", m.StartDate.Date);
                cmd.Parameters.AddWithValue("@EndDate", m.EndDate.Date);
                cmd.Parameters.AddWithValue("@Status", m.Status);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static DataTable GetAllMemberships()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT 
                    ms.MembershipID,
                    m.FullName,        -- ✅ was MemberName
                    p.PlanName,
                    ms.StartDate,
                    ms.EndDate,
                    ms.Status
                 FROM dbo.Memberships ms
                 JOIN dbo.Members m ON ms.MemberID = m.MemberID
                 JOIN dbo.Plans   p ON ms.PlanID   = p.PlanID
                 ORDER BY ms.MembershipID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static bool DeleteMembership(int id)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = "DELETE FROM dbo.Memberships WHERE MembershipID = @MembershipID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MembershipID", id);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}