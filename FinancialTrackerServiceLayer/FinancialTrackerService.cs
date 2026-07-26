using FinancialTrackerDataAccessLibrary;
using FinancialTrackerDataAccessLibrary.Models;
using FinancialTrackerServiceLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTrackerServiceLayer
{
    public class FinancialTrackerService(IFinancialTrackerDataAccessService financialTrackerDataService) : IFinancialTrackerService
    {
        private readonly IFinancialTrackerDataAccessService _financialTrackerDataAccessService = financialTrackerDataService;

        public async Task<bool> SaveExpenseAsync(DebitSaveRequestDTO debitSaveRequestDTO)
        {
            Task<Mexpense> expenseTypeTask =  _financialTrackerDataAccessService.GetExpenseTypeAsync(debitSaveRequestDTO.ExpenseType);

            Task<MsubExpense> subexpenseTypeTask = _financialTrackerDataAccessService.GetSubExpenseTypeAsync(debitSaveRequestDTO.ExpenseSubType);

            await Task.WhenAll(expenseTypeTask, subexpenseTypeTask);

            Mexpense expenseType = await expenseTypeTask;
            MsubExpense subexpenseType = await subexpenseTypeTask;


            var result = await _financialTrackerDataAccessService.AddDebitAsync(new Debit()
            {
                ExpenseId = expenseType.Id,
                SubExpenseId = subexpenseType.Id,
                Amount = (double)debitSaveRequestDTO.Amount,
                CreatedDate = debitSaveRequestDTO.DebitDate.ToDateTime(new TimeOnly()),
                Description = debitSaveRequestDTO.Description                
            });

            return result;
        }

        public async Task<IEnumerable<string>> GetAllExpenseAsync()
        {
            return await _financialTrackerDataAccessService.GetAllExpenseTypesAsync();
        }
    }
}
