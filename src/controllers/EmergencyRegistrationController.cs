using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SuratHealthManagement.DTOs;
using SuratHealthManagement.Services;

namespace SuratHealthManagement.Controllers
{
    [ApiController]
    [Route("api/registration/emergency")]
    public class EmergencyRegistrationController : ControllerBase
    {
        private readonly IEmergencyRegistrationService _emergencyRegistrationService;
        private readonly ILogger<EmergencyRegistrationController> _logger;

        public EmergencyRegistrationController(IEmergencyRegistrationService emergencyRegistrationService,
            ILogger<EmergencyRegistrationController> logger)
        {
            _emergencyRegistrationService = emergencyRegistrationService;
            _logger = logger;
        }

        /// <summary>
        /// Registers an emergency patient post admission with minimal info.
        /// </summary>
        /// <param name="request">Emergency patient registration details</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Registered patient details</returns>
        [HttpPost]
        [Authorize(Roles = "EmergencyStaff")]
        [ProducesResponseType(typeof(EmergencyRegistrationResponseDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<EmergencyRegistrationResponseDto>> RegisterEmergencyPatient(
            [FromBody] EmergencyRegistrationRequestDto request,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation("Received emergency registration request for FullName: {FullName}, AdmissionDate: {AdmissionDate}",
                request.FullName, request.AdmissionDate);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Emergency registration request validation failed: {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }

            var result = await _emergencyRegistrationService.RegisterEmergencyPatientAsync(request, cancellationToken);

            if (result == null)
            {
                _logger.LogError("Emergency registration failed for patient with FullName: {FullName}", request.FullName);
                return BadRequest("Failed to register emergency patient.");
            }

            return CreatedAtAction(nameof(RegisterEmergencyPatient), new { id = result.PatientId }, result);
        }
    }
}
