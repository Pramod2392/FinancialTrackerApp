using FinancialTrackerDataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTrackerDataAccessLibrary
{
    public class FinancialTrackerDataAccessService : IFinancialTrackerDataAccessService
    {
        private readonly FinancialTrackerDBContext _financialTrackerDBContext;

        public FinancialTrackerDataAccessService(FinancialTrackerDBContext financialTrackerDBContext)
        {
            _financialTrackerDBContext = financialTrackerDBContext;
        }

        public async Task<bool> AddDebitAsync(Debit debit)
        {
            _financialTrackerDBContext.Debits.Add(debit);
            return await _financialTrackerDBContext.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Debit>> GetAllDebitsAsync()
        {
            return _financialTrackerDBContext.Debits;
        }

        public async Task<bool> AddCreditAsync(Credit credit)
        {
            _financialTrackerDBContext.Credits.Add(credit);
            return await _financialTrackerDBContext.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Credit>> GetAllCreditsAsync()
        {
            return _financialTrackerDBContext.Credits;
        }

        public async Task<bool> AddSavingAsync(Saving saving)
        {
            _financialTrackerDBContext.Savings.Add(saving);
            return await _financialTrackerDBContext.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Saving>> GetAllSavingsAsync()
        {
            return _financialTrackerDBContext.Savings;
        }


        public async Task<Mexpense> GetExpenseTypeAsync(string expenseName)
        {
            var mexpenseType = await _financialTrackerDBContext.Mexpenses.FirstOrDefaultAsync(x => x.Name == expenseName);
            return mexpenseType;
        }

        public async Task<Mexpense> GetExpenseTypeByIdAsync(int expenseId)
        {
            var mexpenseType = await _financialTrackerDBContext.Mexpenses.FirstOrDefaultAsync(x => x.Id == expenseId);
            return mexpenseType;
        }

        public async Task<MsubExpense> GetSubExpenseTypeAsync(string subExpenseName)
        {
            var msubexpenseType = await _financialTrackerDBContext.MsubExpenses.FirstOrDefaultAsync(x => x.Name == subExpenseName);
            return msubexpenseType;
        }

        public async Task<MsubExpense> GetSubExpenseTypeByIdAsync(int subExpenseId)
        {
            var msubexpenseType = await _financialTrackerDBContext.MsubExpenses.FirstOrDefaultAsync(x => x.Id == subExpenseId);
            return msubexpenseType;
        }

        public async Task<IEnumerable<Mexpense>> GetAllExpenseTypesAsync()
        {
            return await _financialTrackerDBContext.Mexpenses.ToListAsync();
        }

        public async Task<IEnumerable<MsubExpense>> GetAllExpenseSubTypeByExpenseId(int expenseId)
        {
            return await _financialTrackerDBContext.MsubExpenses.Where(x => x.ExpenseId == expenseId).ToListAsync();
        }


        public async Task<IEnumerable<GetAllDebitsModel>> GetAllDebitsWithinRangeAsync(DateOnly fromDate, DateOnly toDate)
        {
            var debitsInRange = _financialTrackerDBContext.Debits.Where(x => x.CreatedDate >= fromDate.ToDateTime(TimeOnly.MinValue) &&
                                                         x.CreatedDate <= toDate.ToDateTime(TimeOnly.MaxValue))
                                .Select(y => new GetAllDebitsModel()
                                {
                                    Expense = y.Expense.Name,
                                    SubExpense = y.SubExpense.Name,
                                    Amount = y.Amount,
                                    DebitDate = DateOnly.FromDateTime(y.CreatedDate),
                                    Description = y.Description
                                });
                                 

            return debitsInRange;

        }

    }
}
