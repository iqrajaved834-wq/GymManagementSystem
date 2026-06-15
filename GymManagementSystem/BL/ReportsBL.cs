using System;
using System.Data;
using GymManagementSystem.DL;

namespace GymManagementSystem.BL
{
    public class ReportsBL
    {
        public static DataTable GetMembersReport(string search = "")
            => ReportsDL.GetMembersReport(search);

        public static DataTable GetAttendanceReport(DateTime from, DateTime to)
            => ReportsDL.GetAttendanceReport(from, to);

        public static DataTable GetPaymentsReport(string status = "All")
            => ReportsDL.GetPaymentsReport(status);

        public static decimal GetTotalRevenue(string status = "Paid")
            => ReportsDL.GetTotalRevenue(status);

        public static DataTable GetExpensesReport(DateTime from, DateTime to, string type = "All")
            => ReportsDL.GetExpensesReport(from, to, type);

        public static decimal GetTotalExpenses()
            => ReportsDL.GetTotalExpenses();

        public static decimal GetNetProfit()
            => ReportsDL.GetTotalRevenue("Paid") - ReportsDL.GetTotalExpenses();
    }
}