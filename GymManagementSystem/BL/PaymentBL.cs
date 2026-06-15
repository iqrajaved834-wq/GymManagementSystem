using System.Data;
using GymManagementSystem.DL;
using GymManagementSystem.Models;

namespace GymManagementSystem.BL
{
    public class PaymentBL
    {
        public static bool AddPayment(PaymentModel p)
        {
            if (p.MembershipID <= 0) return false;
            if (p.Amount <= 0) return false;
            if (string.IsNullOrWhiteSpace(p.PaymentMethod)) return false;
            if (string.IsNullOrWhiteSpace(p.Status)) return false;

            return PaymentDL.AddPayment(p);
        }

        public static DataTable GetMembershipInfo(int membershipID)
        {
            return PaymentDL.GetMembershipInfo(membershipID);
        }

        public static DataTable GetAllPayments()
        {
            return PaymentDL.GetAllPayments();
        }
    }
}