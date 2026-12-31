using FinancialTrackerDataAccessLibrary.Models;
using FinancialTrackerServiceLayer.DTOs;

namespace FinancialTrackerServiceLayer
{
    public interface IFinancialTrackerService
    {
        Task<bool> SaveExpenseAsync(DebitSaveRequestDTO debitSaveRequestDTO);
        Task<IEnumerable<GetAllExpenseTypeResponseDTO>> GetAllExpenseAsync();
        Task<IEnumerable<GetAllSubExpenseByExpenseIdResponseDTO>> GetAllSubExpenseByExpenseIdAsync(int expenseId);
        Task<IEnumerable<GetAllDebitsModel>> GetAllDebitsWithInRangeAsync(DateOnly fromDate, DateOnly toDate);
    }
}