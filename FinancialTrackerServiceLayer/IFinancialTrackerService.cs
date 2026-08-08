using FinancialTrackerServiceLayer.DTOs;

namespace FinancialTrackerServiceLayer
{
    public interface IFinancialTrackerService
    {
        Task<bool> SaveExpenseAsync(DebitSaveRequestDTO debitSaveRequestDTO);
        Task<IEnumerable<GetAllExpenseTypeResponseDTO>> GetAllExpenseAsync();
        Task<IEnumerable<GetAllSubExpenseByExpenseIdResponseDTO>> GetAllSubExpenseByExpenseIdAsync(int expenseId);
    }
}