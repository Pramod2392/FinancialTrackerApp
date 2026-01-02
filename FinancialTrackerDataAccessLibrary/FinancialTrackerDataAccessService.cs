using FinancialTrackerDataAccessLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTrackerDataAccessLibrary
{
    public class FinancialTrackerDataAccessService
    {
        private readonly FinancialTrackerDBContext _financialTrackerDBContext;

        public FinancialTrackerDataAccessService(FinancialTrackerDBContext financialTrackerDBContext)
        {
            _financialTrackerDBContext = financialTrackerDBContext;
        }

        public bool AddDebit(Debit debit)
        {
            _financialTrackerDBContext.Debits.Add(debit);
            return _financialTrackerDBContext.SaveChanges() > 0;
        }

        public IEnumerable<Debit> GetAllDebits()
        {
            return _financialTrackerDBContext.Debits;
        }

        public bool AddCredit(Credit credit)
        {
            _financialTrackerDBContext.Credits.Add(credit);
            return _financialTrackerDBContext.SaveChanges() > 0;
        }

        public IEnumerable<Credit> GetAllCredits()
        {
            return _financialTrackerDBContext.Credits;
        }

        public bool AddSaving(Saving saving)
        {
            _financialTrackerDBContext.Savings.Add(saving);
            return _financialTrackerDBContext.SaveChanges() > 0;
        }

        public IEnumerable<Saving> GetAllSavings()
        {
            return _financialTrackerDBContext.Savings;
        }
    }
}
