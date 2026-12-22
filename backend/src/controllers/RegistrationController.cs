using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SuratHealthManagementSystem.Dtos;
using SuratHealthManagementSystem.Services;

namespace SuratHealthManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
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
        [Authorize(Roles = "Registrar,Admin")]
        public async Task<ActionResult<RegistrationResponseDto>> OnlineRegistration([FromBody] OnlineRegistrationRequestDto request, CancellationToken cancellationToken)
        {
            // Avoid logging PII
            _logger.LogInformation("Initiating online registration.");
            var result = await _registrationService.RegisterOnlineAsync(request, cancellationToken);
            if (result == null)
            {
                _logger.LogWarning("Online registration failed.");
                return BadRequest("Online registration failed.");
            }
            _logger.LogInformation("Online registration successful with RegistrationId: {RegistrationId}", result.RegistrationId);
            return Ok(result);
        }

        [HttpPost("walkin")]
        [Authorize(Roles = "Registrar,Admin")]
        public async Task<ActionResult<RegistrationResponseDto>> WalkinRegistration([FromBody] WalkinRegistrationRequestDto request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Initiating walk-in registration.");
            var result = await _registrationService.RegisterWalkinAsync(request, cancellationToken);
            if (result == null)
            {
                _logger.LogWarning("Walk-in registration failed.");
                return BadRequest("Walk-in registration failed.");
            }
            _logger.LogInformation("Walk-in registration successful with RegistrationId: {RegistrationId}", result.RegistrationId);
            return Ok(result);
        }
    }
}
