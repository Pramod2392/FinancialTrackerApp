using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FinancialTrackerServiceLayer.DTOs;
using FinancialTrackerServiceLayer;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Net;

namespace FinancialTrackerBackendAPI.Controllers
{
    [Route("api/[controller]/")]
    [ApiController]
    public class DebitController(IFinancialTrackerService financialTrackerService, ILogger<DebitController> logger) : ControllerBase
    {
        private readonly IFinancialTrackerService _financialTrackerService = financialTrackerService;
        private readonly ILogger<DebitController> _logger = logger;

        [HttpPost]
        [Route("save")]
        public async Task<ActionResult> SaveAsync(DebitSaveRequestDTO debitSaveRequestDTO)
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
                _logger.LogError("Exception during Saving the expense. Exception message : {ExceptionMessage}", ex.Message);
                return Problem(detail:$"{ex.Message}",statusCode:StatusCodes.Status500InternalServerError);                
            }
        }

        [HttpGet]
        [Route("getallexpensetypes")]
        public async Task<ActionResult<IEnumerable<GetAllExpenseTypeResponseDTO>>> GetAllExpenseTypes()
        {
            try
            {
                var expenseTypes = await _financialTrackerService.GetAllExpenseAsync();
                return Ok(expenseTypes);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception while fetching all expense types. Exception message : {ExceptionMessage}", ex.Message);
                return Problem(detail: ex.Message,statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet]
        [Route("getallsubexpensebyexpenseid/{expenseId}")]
        public async Task<ActionResult<IEnumerable<GetAllSubExpenseByExpenseIdResponseDTO>>> GetAllSubExpensesByExpenseId([FromRoute] int expenseId)
        {
            try
            {
                var expenseSubTypes = await _financialTrackerService.GetAllSubExpenseByExpenseIdAsync(Convert.ToInt32(expenseId));
                return Ok(expenseSubTypes);
            }
            catch (Exception ex)
            {
                _logger.LogError($" Exception occured while fetching subexpense for the given expense id. The exception message is {ex.Message}");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status500InternalServerError);                
            }
        }

    }    
}
