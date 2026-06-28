namespace LibraryManagementSystem.Strategies
{
    public class FacultyFeeStrategy : ILateFeeStrategy
    {
        public decimal CalculateLateFee(int daysLate)
        {
            return daysLate * 0.50m;
        }
    }
}