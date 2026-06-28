using LibraryManagementSystem.Strategies;

namespace LibraryManagementSystem.Models
{
    public class StudentMember : Member
    {
        public StudentMember()
        {
            LateFeeStrategy = new StudentFeeStrategy();
        }
    }
}