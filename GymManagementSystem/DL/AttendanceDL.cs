using System;
using System.Data;
using Microsoft.Data.SqlClient;
using GymManagementSystem.Models;

namespace GymManagementSystem.DL
{
    public class AttendanceDL
    {
        public static bool AlreadyMarkedToday(int memberID)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT COUNT(*) FROM dbo.Attendance
                                 WHERE MemberID = @MemberID
                                 AND AttendanceDate = CAST(GETDATE() AS DATE)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MemberID", memberID);
                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public static bool MarkAttendance(AttendanceModel a)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"INSERT INTO dbo.Attendance (MemberID, AttendanceDate, AttendanceTime)
                                 VALUES (@MemberID, CAST(GETDATE() AS DATE), CAST(GETDATE() AS TIME))";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MemberID", a.MemberID);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

     
        public static DataTable GetMemberInfo(int memberID)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT 
                                    mb.MemberID,
                                    mb.FullName,
                                    ms.Status AS MembershipStatus
                                 FROM dbo.Members mb
                                 LEFT JOIN dbo.Memberships ms ON mb.MemberID = ms.MemberID
                                 WHERE mb.MemberID = @MemberID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MemberID", memberID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // All attendance records
        public static DataTable GetAllAttendance()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT
                                    a.AttendanceID,
                                    m.FullName,
                                    a.AttendanceDate,
                                    CONVERT(VARCHAR, a.AttendanceTime, 108) AS AttendanceTime
                                 FROM dbo.Attendance a
                                 INNER JOIN dbo.Members m ON a.MemberID = m.MemberID
                                 ORDER BY a.AttendanceDate DESC, a.AttendanceTime DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

     
        public static DataTable SearchByName(string name)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT
                                    a.AttendanceID,
                                    m.FullName,
                                    a.AttendanceDate,
                                    CONVERT(VARCHAR, a.AttendanceTime, 108) AS AttendanceTime
                                 FROM dbo.Attendance a
                                 INNER JOIN dbo.Members m ON a.MemberID = m.MemberID
                                 WHERE m.FullName LIKE '%' + @Name + '%'
                                 ORDER BY a.AttendanceDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Search by date
        public static DataTable SearchByDate(DateTime date)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT
                                    a.AttendanceID,
                                    m.FullName,
                                    a.AttendanceDate,
                                    CONVERT(VARCHAR, a.AttendanceTime, 108) AS AttendanceTime
                                 FROM dbo.Attendance a
                                 INNER JOIN dbo.Members m ON a.MemberID = m.MemberID
                                 WHERE a.AttendanceDate = @Date
                                 ORDER BY a.AttendanceTime DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Date", date.Date);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        
        public static int GetTodayCount()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM dbo.Attendance WHERE AttendanceDate = CAST(GETDATE() AS DATE)";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static int GetMonthlyCount()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"SELECT COUNT(*) FROM dbo.Attendance
                                 WHERE MONTH(AttendanceDate) = MONTH(GETDATE())
                                 AND YEAR(AttendanceDate) = YEAR(GETDATE())";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}