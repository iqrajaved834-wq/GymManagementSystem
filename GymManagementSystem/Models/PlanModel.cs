namespace GymManagementSystem.Models
{
    public class PlanModel
    {
        public int PlanID { get; set; }
        public string PlanName { get; set; }
        public int DurationMonths { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
    }
}