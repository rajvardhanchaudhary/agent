using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Surat.eHealthSystem.Dtos;
using Surat.eHealthSystem.Services;

namespace Surat.eHealthSystem.Controllers
{
    [ApiController]
    [Route("api/registrations")]
    [Authorize(Roles = "Staff,Operator")]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;
        private readonly ILogger<RegistrationController> _logger;

        public RegistrationController(IRegistrationService registrationService, ILogger<RegistrationController> logger)
        {
            _registrationService = registrationService;
            _logger = logger;
        }

        [HttpPost("online")]
        public async Task<ActionResult<RegistrationResponseDto>> RegisterOnlineAsync([FromBody] OnlineRegistrationRequestDto request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("RegisterOnlineAsync: called with patient name {PatientName}", request.PatientName);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("RegisterOnlineAsync: Invalid model state for patient {PatientName}", request.PatientName);
                return BadRequest(ModelState);
            }

            try
            {
                var response = await _registrationService.RegisterOnlineAsync(request, cancellationToken).ConfigureAwait(false);
                _logger.LogInformation("RegisterOnlineAsync: successful for patient {PatientName}, registration id {RegistrationId}", response.PatientName, response.Id);
                return CreatedAtAction(nameof(RegisterOnlineAsync), new { id = response.Id }, response);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "RegisterOnlineAsync: Exception for patient {PatientName}", request.PatientName);
                return StatusCode(500, "Internal server error occurred during online registration.");
            }
        }

        [HttpPost("walkin")]
        public async Task<ActionResult<RegistrationResponseDto>> RegisterWalkInAsync([FromBody] WalkinRegistrationRequestDto request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("RegisterWalkInAsync: called with patient name {PatientName}", request.PatientName);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("RegisterWalkInAsync: Invalid model state for patient {PatientName}", request.PatientName);
                return BadRequest(ModelState);
            }

            try
            {
                var response = await _registrationService.RegisterWalkInAsync(request, cancellationToken).ConfigureAwait(false);
                _logger.LogInformation("RegisterWalkInAsync: successful for patient {PatientName}, registration id {RegistrationId}", response.PatientName, response.Id);
                return CreatedAtAction(nameof(RegisterWalkInAsync), new { id = response.Id }, response);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "RegisterWalkInAsync: Exception for patient {PatientName}", request.PatientName);
                return StatusCode(500, "Internal server error occurred during walk-in registration.");
            }
        }
    }
}
