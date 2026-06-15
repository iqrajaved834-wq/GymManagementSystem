using System;

namespace GymManagementSystem.Models
{
    public class AttendanceModel
    {
        public int AttendanceID { get; set; }
        public int MemberID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public TimeSpan AttendanceTime { get; set; }
    }
}