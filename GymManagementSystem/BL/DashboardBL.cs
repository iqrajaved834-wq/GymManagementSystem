using GymManagementSystem.DL;

namespace GymManagementSystem.BL
{
    public class DashboardBL
    {
        public static int GetTotalMembers() => DashboardDL.GetTotalMembers();
        public static int GetTotalTrainers() => DashboardDL.GetTotalTrainers();
        public static int GetActiveMembers() => DashboardDL.GetActiveMembers();
        public static int GetTodayAttendance() => DashboardDL.GetTodayAttendance();
        public static decimal GetMonthlyRevenue() => DashboardDL.GetMonthlyRevenue();
        public static decimal GetMonthlyExpenses() => DashboardDL.GetMonthlyExpenses();
        public static int GetExpiringThisMonth() => DashboardDL.GetExpiringThisMonth();
        public static int GetPendingPayments() => DashboardDL.GetPendingPayments();
        public static decimal GetNetProfit()
        {
            return DashboardDL.GetMonthlyRevenue() - DashboardDL.GetMonthlyExpenses();
        }
    }
}