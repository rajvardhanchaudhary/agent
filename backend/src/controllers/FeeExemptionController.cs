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
    [Route("api/patient-fee-status")]
    [Authorize]
    public class FeeExemptionController : ControllerBase
    {
        private readonly IFeeExemptionService _feeExemptionService;
        private readonly ILogger<FeeExemptionController> _logger;

        public FeeExemptionController(IFeeExemptionService feeExemptionService, ILogger<FeeExemptionController> logger)
        {
            _feeExemptionService = feeExemptionService;
            _logger = logger;
        }

        [HttpGet("{patientId:int}")]
        public async Task<ActionResult<PatientFeeStatusDto>> GetFeeStatusAsync(int patientId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Received fee status request for patient {PatientId}", patientId);

            if (patientId <= 0)
            {
                _logger.LogWarning("Invalid patient id {PatientId} in fee status request", patientId);
                return BadRequest("Invalid patient id.");
            }

            var feeStatus = await _feeExemptionService.EvaluateFeeStatusAsync(patientId, cancellationToken).ConfigureAwait(false);

            return Ok(feeStatus);
        }
    }
}
