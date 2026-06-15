using GymManagementSystem.DL;
using GymManagementSystem.Models;
using System.Data;

namespace GymManagementSystem.BL
{
    public class MemberBL
    {
        public static DataTable GetAllMembers()
        {
            return MemberDL.GetAllMembers();
        }
        public static DataRow GetMemberById(int id)
        {
            return MemberDL.GetMemberById(id);
        }

        public static void AddMember(Member m)
        {
            MemberDL.AddMember(m);
        }

        public static void UpdateMember(Member m)
        {
            MemberDL.UpdateMember(m);
        }

        public static void DeleteMember(int id)
        {
            MemberDL.DeleteMember(id);
        }
    }
}