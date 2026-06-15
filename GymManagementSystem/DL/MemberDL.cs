using Microsoft.Data.SqlClient;
using System;
using System.Data;
using GymManagementSystem.Models;

namespace GymManagementSystem.DL
{
    public class MemberDL
    {
        public static DataTable GetAllMembers()
        {    
            using (SqlConnection con = DBHelper.GetConnection())
            {   
                string query = "SELECT * FROM Members";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public static void AddMember(Member m)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"INSERT INTO Members 
        (FullName, CNIC, Gender, DOB, Phone, Email, Address, JoinDate)
        VALUES 
        (@FullName, @CNIC, @Gender, @DOB, @Phone, @Email, @Address, @JoinDate)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FullName", m.FullName);
                    cmd.Parameters.AddWithValue("@CNIC", m.CNIC);
                    cmd.Parameters.AddWithValue("@Gender", m.Gender);
                    cmd.Parameters.AddWithValue("@DOB", m.DOB);
                    cmd.Parameters.AddWithValue("@Phone", m.Phone);
                    cmd.Parameters.AddWithValue("@Email", m.Email);
                    cmd.Parameters.AddWithValue("@Address", m.Address);
                    cmd.Parameters.AddWithValue("@JoinDate", m.JoinDate);

                    con.Open();   
                    cmd.ExecuteNonQuery();
                } 
            } 
        }
        public static DataRow GetMemberById(int id)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = "SELECT * FROM Members WHERE MemberID=@id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                        return dt.Rows[0];

                    return null;
                }
            }
        }
        public static void UpdateMember(Member m)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"UPDATE Members SET
                    FullName=@FullName,
                    CNIC=@CNIC,
                    Gender=@Gender,
                    DOB=@DOB,
                    Phone=@Phone,
                    Email=@Email,
                    Address=@Address,
                    JoinDate=@JoinDate
                    WHERE MemberID=@MemberID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MemberID", m.MemberID);
                    cmd.Parameters.AddWithValue("@FullName", m.FullName);
                    cmd.Parameters.AddWithValue("@CNIC", m.CNIC);
                    cmd.Parameters.AddWithValue("@Gender", m.Gender);
                    cmd.Parameters.AddWithValue("@DOB", m.DOB);
                    cmd.Parameters.AddWithValue("@Phone", m.Phone);
                    cmd.Parameters.AddWithValue("@Email", m.Email);
                    cmd.Parameters.AddWithValue("@Address", m.Address);
                    cmd.Parameters.AddWithValue("@JoinDate", m.JoinDate);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteMember(int id)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query =
                    "DELETE FROM Members WHERE MemberID=@id";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();

                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        throw new Exception(
                            "No member found with this ID.");
                    }
                }
            }
        }
    }
}