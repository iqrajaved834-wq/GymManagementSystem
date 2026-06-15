using Microsoft.Data.SqlClient;

namespace GymManagementSystem.DL
{
    public class UserDL
    {
        public static bool ValidateUser
     (
     string username,
     string password,
     string role
      )
        {
            string query =
 @"SELECT COUNT(*)
FROM Users
WHERE LTRIM(RTRIM(Username)) = LTRIM(RTRIM(@Username))
AND LTRIM(RTRIM(Password)) = LTRIM(RTRIM(@Password))
AND LTRIM(RTRIM(Role)) = LTRIM(RTRIM(@Role))";

            SqlConnection con =
                DBHelper.GetConnection();

            con.Open();

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);
            cmd.Parameters.AddWithValue("@Role", role);

            int count =
                (int)cmd.ExecuteScalar();

            con.Close();

            return count > 0;
        }
    }
}