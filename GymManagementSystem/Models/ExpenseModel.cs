using System;

namespace GymManagementSystem.Models
{
    public class ExpenseModel
    {
        public int ExpenseID { get; set; }
        public string ExpenseType { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Description { get; set; }
    }
}