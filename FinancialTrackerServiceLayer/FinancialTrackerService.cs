using FinancialTrackerDataAccessLibrary;
using FinancialTrackerDataAccessLibrary.Models;
using FinancialTrackerServiceLayer.DTOs;
using MapsterMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTrackerServiceLayer
{
    public class FinancialTrackerService(IFinancialTrackerDataAccessService financialTrackerDataService, IMapper mapper) : IFinancialTrackerService
    {
        private readonly IFinancialTrackerDataAccessService _financialTrackerDataAccessService = financialTrackerDataService;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> SaveExpenseAsync(DebitSaveRequestDTO debitSaveRequestDTO)
        {
            var expenseType = await _financialTrackerDataAccessService.GetExpenseTypeByIdAsync(debitSaveRequestDTO.expenseTypeId);

            var subexpenseType = await _financialTrackerDataAccessService.GetSubExpenseTypeByIdAsync(debitSaveRequestDTO.expenseSubTypeId);
            
            var result = await _financialTrackerDataAccessService.AddDebitAsync(new Debit()
            {
                ExpenseId = debitSaveRequestDTO.expenseTypeId,
                SubExpenseId = debitSaveRequestDTO.expenseSubTypeId,
                Amount = (double)debitSaveRequestDTO.Amount,
                CreatedDate = debitSaveRequestDTO.DebitDate.ToDateTime(new TimeOnly()),
                Description = debitSaveRequestDTO.Description                
            });

            return result;
        }

        public async Task<IEnumerable<GetAllExpenseTypeResponseDTO>> GetAllExpenseAsync()
        {
            var allExpenseTypes =  await _financialTrackerDataAccessService.GetAllExpenseTypesAsync();
            var getAllExpenseTypesResponse = _mapper.Map<IEnumerable<GetAllExpenseTypeResponseDTO>>(allExpenseTypes);
            return getAllExpenseTypesResponse;
        }

        public async Task<IEnumerable<GetAllSubExpenseByExpenseIdResponseDTO>> GetAllSubExpenseByExpenseIdAsync(int expenseId)
        {
            var subexpenseList = await _financialTrackerDataAccessService.GetAllExpenseSubTypeByExpenseId(expenseId);
            var responseDTO = _mapper.Map<IEnumerable<GetAllSubExpenseByExpenseIdResponseDTO>>(subexpenseList);
            return responseDTO;
        }


        public async Task<IEnumerable<GetAllDebitsModel>> GetAllDebitsWithInRangeAsync(DateOnly fromDate, DateOnly toDate)
        {
            var debitsInRange = await _financialTrackerDataAccessService.GetAllDebitsWithinRangeAsync(fromDate, toDate);
            return debitsInRange;
        }
    }
}
