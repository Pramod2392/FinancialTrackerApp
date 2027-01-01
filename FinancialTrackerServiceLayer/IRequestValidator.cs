namespace FinancialTrackerServiceLayer
{
    public interface IRequestValidator
    {
        Task<bool> IsExpenseSubTypeValid(int expenseSubTypeId);
        Task<bool> IsExpenseTypeValid(int expenseTypeId);
    }
}