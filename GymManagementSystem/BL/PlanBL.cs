using System.Data;
using GymManagementSystem.DL;
using GymManagementSystem.Models;

namespace GymManagementSystem.BL
{
    public class PlanBL
    {
        public static bool AddPlan(PlanModel plan)
        {
            if (string.IsNullOrWhiteSpace(plan.PlanName))
                return false;

            if (plan.Price <= 0)
                return false;

            return PlanDL.AddPlan(plan);
        }

        public static DataTable GetAllPlans()
        {
            return PlanDL.GetAllPlans();
        }

        public static bool UpdatePlan(PlanModel plan)
        {
            if (plan.PlanID <= 0)
                return false;

            return PlanDL.UpdatePlan(plan);
        }

        public static bool DeletePlan(int id)
        {
            if (id <= 0)
                return false;

            return PlanDL.DeletePlan(id);
        }
    }
}