using FinancialTrackerDataAccessLibrary.Models;

namespace FinancialTrackerDataAccessLibrary
{
    public interface IFinancialTrackerDataAccessService
    {
        Task<bool> AddCreditAsync(Credit credit);
        Task<bool> AddDebitAsync(Debit debit);
        Task<bool> AddSavingAsync(Saving saving);
        Task<IEnumerable<Credit>> GetAllCreditsAsync();
        Task<IEnumerable<Debit>> GetAllDebitsAsync();
        Task<IEnumerable<Saving>> GetAllSavingsAsync();
        Task<Mexpense> GetExpenseTypeAsync(string expenseName);
        Task<MsubExpense> GetSubExpenseTypeAsync(string subExpenseName);
        Task<IEnumerable<Mexpense>> GetAllExpenseTypesAsync();
        Task<IEnumerable<MsubExpense>> GetAllExpenseSubTypeByExpenseId(int expenseId);
        Task<Mexpense> GetExpenseTypeByIdAsync(int expenseId);
        Task<MsubExpense> GetSubExpenseTypeByIdAsync(int subExpenseId);
        Task<IEnumerable<GetAllDebitsModel>> GetAllDebitsWithinRangeAsync(DateOnly fromDate, DateOnly toDate);
    }
}