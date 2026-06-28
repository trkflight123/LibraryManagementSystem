namespace LibraryManagementSystem.Strategies
{
    public class StudentFeeStrategy : ILateFeeStrategy
    {
        public decimal CalculateLateFee(int daysLate)
        {
            return daysLate * 2.00m;
        }
    }
}