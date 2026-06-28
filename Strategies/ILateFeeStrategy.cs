namespace LibraryManagementSystem.Strategies
{
    public interface ILateFeeStrategy
    {
        decimal CalculateLateFee(int daysLate);
    }
}