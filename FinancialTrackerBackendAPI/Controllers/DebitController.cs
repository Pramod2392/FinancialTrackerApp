using FinancialTrackerDataAccessLibrary.Models;
using FinancialTrackerServiceLayer;
using FinancialTrackerServiceLayer.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.Resource;
using System.Net;

namespace FinancialTrackerBackendAPI.Controllers
{
    [Route("api/[controller]/")]
    [ApiController]
    [Authorize]
    [RequiredScope("finances.read")]
    public class DebitController(IFinancialTrackerService financialTrackerService, ILogger<DebitController> logger, IRequestValidator requestValidator) : ControllerBase
    {
        private readonly IFinancialTrackerService _financialTrackerService = financialTrackerService;
        private readonly ILogger<DebitController> _logger = logger;
        private readonly IRequestValidator _requestValidator = requestValidator;

        [HttpPost]
        [Route("save")]
        public async Task<ActionResult> SaveAsync(DebitSaveRequestDTO debitSaveRequestDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (await _requestValidator.IsExpenseTypeValid(debitSaveRequestDTO.expenseTypeId) is not true)
            {
                return BadRequest("Expense type is not valid");
            }

            if (await _requestValidator.IsExpenseSubTypeValid(debitSaveRequestDTO.expenseSubTypeId) is not true)
            {
                return BadRequest("Expense sub type is not valid");
            }

            try
            {
                await _financialTrackerService.SaveExpenseAsync(debitSaveRequestDTO);

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception during Saving the expense. Exception message : {ExceptionMessage}", ex.Message);
                return Problem(detail: $"{ex.Message}", statusCode: StatusCodes.Status500InternalServerError);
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
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status500InternalServerError);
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

        [HttpGet]
        [Route("getalldebitswithinrange/{fromDate}/{toDate}")]
        public async Task<ActionResult<IEnumerable<GetAllDebitsModel>>> GetAllDebitsWithinRange(DateOnly fromDate, DateOnly toDate)
        {
            if (toDate > DateOnly.FromDateTime(DateTime.Today))
                BadRequest("toDate cannot be a future date");

            if (toDate < fromDate)
                BadRequest("toDate cannot be less than fromDate");

            var debitsInRange = await _financialTrackerService.GetAllDebitsWithInRangeAsync(fromDate, toDate);

            return Ok(debitsInRange);
        }



    }    
}
