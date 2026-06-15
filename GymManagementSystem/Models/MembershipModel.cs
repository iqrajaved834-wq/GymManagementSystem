namespace GymManagementSystem.Models
{
    public class MembershipModel
    {
        public int MembershipID { get; set; }
        public int MemberID { get; set; }
        public int PlanID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
    }
}