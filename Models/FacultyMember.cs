using LibraryManagementSystem.Strategies;

namespace LibraryManagementSystem.Models
{
    public class FacultyMember : Member
    {
        public FacultyMember()
        {
            LateFeeStrategy = new FacultyFeeStrategy();
        }
    }
}