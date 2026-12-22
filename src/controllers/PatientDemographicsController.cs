using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SuratEHealthSystem.Dtos.PatientDemographics;
using SuratEHealthSystem.Services.Interfaces;

namespace SuratEHealthSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Staff,Operator,Clinician,Patient")]
    public class PatientDemographicsController : ControllerBase
    {
        private readonly IPatientDemographicsService _patientDemographicsService;
        private readonly ILogger<PatientDemographicsController> _logger;

        public PatientDemographicsController(IPatientDemographicsService patientDemographicsService, ILogger<PatientDemographicsController> logger)
        {
            _patientDemographicsService = patientDemographicsService ?? throw new ArgumentNullException(nameof(patientDemographicsService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet("{patientId:guid}")]
        public async Task<ActionResult<PatientDemographicsResponseDto>> GetPatientAsync(Guid patientId, CancellationToken cancellationToken)
        {
            try
            {
                // Check granular authorization: if user is patient role, ensure ownership
                if (User.IsInRole("Patient"))
                {
                    var userPatientIdClaim = User.FindFirst("patientId")?.Value;
                    if (!Guid.TryParse(userPatientIdClaim, out var userPatientId) || userPatientId != patientId)
                    {
                        _logger.LogWarning("User with patient role tried to access another patient's demographics, PatientId:{PatientId}", patientId);
                        return Forbid();
                    }
                }

                var patient = await _patientDemographicsService.GetPatientByIdAsync(patientId, cancellationToken);
                return Ok(patient);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Patient with id {PatientId} not found", patientId);
                return NotFound(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching patient demographics for id {PatientId}", patientId);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpPost]
        public async Task<ActionResult<PatientDemographicsResponseDto>> CreateOrUpdatePatientAsync([FromBody] PatientDemographicsRequestDto requestDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Additional input validations for dates etc. handled by DTO
                var result = await _patientDemographicsService.CreateOrUpdatePatientAsync(requestDto, cancellationToken);
                return Ok(result);
            }
            catch (FormatException ex)
            {
                _logger.LogWarning(ex, "Invalid date format in request");
                return BadRequest(new { Message = "Invalid date format for DateOfBirth. Use ISO format." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating or updating patient demographics");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }
    }
}
