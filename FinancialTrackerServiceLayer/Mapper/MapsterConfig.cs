using FinancialTrackerDataAccessLibrary.Models;
using FinancialTrackerServiceLayer.DTOs;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTrackerServiceLayer.Mapper
{
    public class MapsterConfig : IRegister
    {
        public void Register(TypeAdapterConfig typeAdapterConfig)
        {            
            typeAdapterConfig.NewConfig<Mexpense, GetAllExpenseTypeResponseDTO>()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.ExpenseType, src => src.Name);

            typeAdapterConfig.NewConfig<MsubExpense, GetAllSubExpenseByExpenseIdResponseDTO>()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.SubExpense, src => src.Name);
        }
    }
}
