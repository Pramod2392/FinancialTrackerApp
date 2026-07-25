using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FinancialTrackerServiceLayer.DTOs;
using FinancialTrackerServiceLayer;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Net;

namespace FinancialTrackerBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DebitController(IFinancialTrackerService financialTrackerService) : ControllerBase
    {
        private readonly IFinancialTrackerService _financialTrackerService = financialTrackerService;

        [HttpPost]
        [Route("/save")]
        public async Task<IActionResult> SaveAsync(DebitSaveRequestDTO debitSaveRequestDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _financialTrackerService.SaveExpenseAsync(debitSaveRequestDTO);

                return Ok();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }    
}
