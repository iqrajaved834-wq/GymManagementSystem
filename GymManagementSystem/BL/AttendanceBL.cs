using System;
using System.Data;
using GymManagementSystem.DL;
using GymManagementSystem.Models;

namespace GymManagementSystem.BL
{
    public class AttendanceBL
    {
        public static bool AlreadyMarkedToday(int memberID)
        {
            return AttendanceDL.AlreadyMarkedToday(memberID);
        }

        public static bool MarkAttendance(AttendanceModel a)
        {
            if (a.MemberID <= 0) return false;
            if (AlreadyMarkedToday(a.MemberID)) return false;
            return AttendanceDL.MarkAttendance(a);
        }

        public static DataTable GetMemberInfo(int memberID)
        {
            return AttendanceDL.GetMemberInfo(memberID);
        }

        public static DataTable GetAllAttendance()
        {
            return AttendanceDL.GetAllAttendance();
        }

        public static DataTable SearchByName(string name)
        {
            return AttendanceDL.SearchByName(name);
        }

        public static DataTable SearchByDate(DateTime date)
        {
            return AttendanceDL.SearchByDate(date);
        }

        public static int GetTodayCount() => AttendanceDL.GetTodayCount();
        public static int GetMonthlyCount() => AttendanceDL.GetMonthlyCount();
    }
}