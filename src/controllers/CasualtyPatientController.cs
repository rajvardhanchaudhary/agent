using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SuratEHealthSystem.Dtos.CasualtyPatient;
using SuratEHealthSystem.Services.Interfaces;

namespace SuratEHealthSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Staff,Operator")]
    public class CasualtyPatientController : ControllerBase
    {
        private readonly ICasualtyPatientService _casualtyPatientService;
        private readonly ILogger<CasualtyPatientController> _logger;

        public CasualtyPatientController(ICasualtyPatientService casualtyPatientService, ILogger<CasualtyPatientController> logger)
        {
            _casualtyPatientService = casualtyPatientService;
            _logger = logger;
        }

        /// <summary>
        /// Register casualty/emergency patient after initial treatment entry.
        /// Ensures all required demographics are captured before finalizing.
        /// </summary>
        /// <param name="requestDto">Casualty patient registration details</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Casualty patient registration response</returns>
        [HttpPost]
        [Route("register")]
        public async Task<ActionResult<PostCasualtyPatientResponseDto>> RegisterCasualtyPatientAsync([FromBody] PostCasualtyPatientRequestDto requestDto, CancellationToken cancellationToken)
        {
            _logger.LogInformation("RegisterCasualtyPatientAsync: Received request for PatientId {PatientId}", requestDto.PatientId);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("RegisterCasualtyPatientAsync: Invalid model state for PatientId {PatientId}", requestDto.PatientId);
                return BadRequest(ModelState);
            }

            try
            {
                var responseDto = await _casualtyPatientService.RegisterCasualtyPatientAsync(requestDto, cancellationToken);
                _logger.LogInformation("RegisterCasualtyPatientAsync: Successfully registered patient {PatientId} with CasualtyPatientId {CasualtyPatientId}", requestDto.PatientId, responseDto.CasualtyPatientId);
                return CreatedAtAction(nameof(RegisterCasualtyPatientAsync), new { id = responseDto.CasualtyPatientId }, responseDto);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "RegisterCasualtyPatientAsync: Validation error for PatientId {PatientId}", requestDto.PatientId);
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RegisterCasualtyPatientAsync: Unexpected error for PatientId {PatientId}", requestDto.PatientId);
                return StatusCode(500, new { Message = "An unexpected error occurred. Please try again later." });
            }
        }
    }
}
