using System;

namespace GymManagementSystem.Models
{
    public class Trainer
    {
        public int TrainerID { get; set; }

        public string FullName { get; set; }

        public string CNIC { get; set; }

        public string Gender { get; set; }

        public DateTime DOB { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public string Specialization { get; set; }

        public decimal Salary { get; set; }

        public DateTime JoinDate { get; set; }
    }
}