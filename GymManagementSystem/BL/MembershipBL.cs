using System;
using System.Data;
using GymManagementSystem.DL;
using GymManagementSystem.Models;

namespace GymManagementSystem.BL
{
    public class MembershipBL
    {
        public static bool AssignMembership(MembershipModel m)
        {
            if (m.MemberID <= 0) return false;
            if (m.PlanID <= 0) return false;
            if (m.EndDate <= m.StartDate) return false;

            m.Status = "Active";
            return MembershipDL.AssignMembership(m);
        }

        public static DataTable GetAllMemberships()
        {
            return MembershipDL.GetAllMemberships();
        }

        public static bool DeleteMembership(int id)
        {
            if (id <= 0) return false;
            return MembershipDL.DeleteMembership(id);
        }
    }
}