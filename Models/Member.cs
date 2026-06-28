using LibraryManagementSystem.Strategies;

namespace LibraryManagementSystem.Models
{
    public abstract class Member
    {
        public int MemberId { get; set; }

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string Phone { get; set; } = "";

        public string Status { get; set; } = "Active";

        protected ILateFeeStrategy? LateFeeStrategy { get; set; }

        public decimal CalculateFee(int daysLate)
        {
            if (LateFeeStrategy == null)
                return 0;

            return LateFeeStrategy.CalculateLateFee(daysLate);
        }
    }
}