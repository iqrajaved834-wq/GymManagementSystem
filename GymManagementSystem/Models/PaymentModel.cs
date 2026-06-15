using System;

namespace GymManagementSystem.Models
{
    public class PaymentModel
    {
        public int PaymentID { get; set; }
        public int MembershipID { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
    }
}