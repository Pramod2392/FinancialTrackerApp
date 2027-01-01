using FinancialTrackerDataAccessLibrary;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTrackerServiceLayer
{
    public class RequestValidator(IFinancialTrackerDataAccessService financialTrackerDataAccessService) : IRequestValidator
    {
        private readonly IFinancialTrackerDataAccessService _financialTrackerDataAccessService = financialTrackerDataAccessService;
        public async Task<bool> IsExpenseTypeValid(int expenseTypeId)
        {
            if (await _financialTrackerDataAccessService.GetExpenseTypeByIdAsync(expenseTypeId) == null)
                return false;

            return true;
        }

        public async Task<bool> IsExpenseSubTypeValid(int expenseSubTypeId)
        {
            if (await _financialTrackerDataAccessService.GetSubExpenseTypeByIdAsync(expenseSubTypeId) == null)
                return false;

            return true;
        }
    }
}
