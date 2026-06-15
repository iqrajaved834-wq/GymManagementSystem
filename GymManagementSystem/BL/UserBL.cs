using GymManagementSystem.DL;

namespace GymManagementSystem.BL
{
    public class UserBL
    {
        public static bool Login
 (
     string username,
     string password,
     string role
 )
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (string.IsNullOrWhiteSpace(role))
                return false;

            return UserDL.ValidateUser
            (
                username,
                password,
                role
            );
        }
    }
}