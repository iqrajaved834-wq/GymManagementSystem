using Microsoft.Data.SqlClient;
using System.Data;
using GymManagementSystem.Models;

namespace GymManagementSystem.DL
{
    public class TrainerDL
    {
        public static DataTable GetAllTrainers()
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = "SELECT * FROM Trainers";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }

        public static DataRow GetTrainerById(int id)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query =
                    "SELECT * FROM Trainers WHERE TrainerID=@id";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0];
                    }

                    return null;
                }
            }
        }

        public static void AddTrainer(Trainer t)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"
                INSERT INTO Trainers
                (
                    FullName,
                    CNIC,
                    Gender,
                    DOB,
                    Phone,
                    Email,
                    Address,
                    Specialization,
                    Salary,
                    JoinDate
                )
                VALUES
                (
                    @FullName,
                    @CNIC,
                    @Gender,
                    @DOB,
                    @Phone,
                    @Email,
                    @Address,
                    @Specialization,
                    @Salary,
                    @JoinDate
                )";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FullName", t.FullName);
                    cmd.Parameters.AddWithValue("@CNIC", t.CNIC);
                    cmd.Parameters.AddWithValue("@Gender", t.Gender);
                    cmd.Parameters.AddWithValue("@DOB", t.DOB);
                    cmd.Parameters.AddWithValue("@Phone", t.Phone);
                    cmd.Parameters.AddWithValue("@Email", t.Email);
                    cmd.Parameters.AddWithValue("@Address", t.Address);
                    cmd.Parameters.AddWithValue("@Specialization", t.Specialization);
                    cmd.Parameters.AddWithValue("@Salary", t.Salary);
                    cmd.Parameters.AddWithValue("@JoinDate", t.JoinDate);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateTrainer(Trainer t)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query = @"
                UPDATE Trainers
                SET
                    FullName=@FullName,
                    CNIC=@CNIC,
                    Gender=@Gender,
                    DOB=@DOB,
                    Phone=@Phone,
                    Email=@Email,
                    Address=@Address,
                    Specialization=@Specialization,
                    Salary=@Salary,
                    JoinDate=@JoinDate
                WHERE TrainerID=@TrainerID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@TrainerID", t.TrainerID);
                    cmd.Parameters.AddWithValue("@FullName", t.FullName);
                    cmd.Parameters.AddWithValue("@CNIC", t.CNIC);
                    cmd.Parameters.AddWithValue("@Gender", t.Gender);
                    cmd.Parameters.AddWithValue("@DOB", t.DOB);
                    cmd.Parameters.AddWithValue("@Phone", t.Phone);
                    cmd.Parameters.AddWithValue("@Email", t.Email);
                    cmd.Parameters.AddWithValue("@Address", t.Address);
                    cmd.Parameters.AddWithValue("@Specialization", t.Specialization);
                    cmd.Parameters.AddWithValue("@Salary", t.Salary);
                    cmd.Parameters.AddWithValue("@JoinDate", t.JoinDate);

                    con.Open();

                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        throw new Exception(
                            "No trainer found with this ID.");
                    }
                }
            }
        }

        public static void DeleteTrainer(int id)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                string query =
                    "DELETE FROM Trainers WHERE TrainerID=@id";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();

                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        throw new Exception(
                            "No trainer found with this ID.");
                    }
                }
            }
        }
    }
}