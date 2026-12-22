using System;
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
    [Authorize]
    public class FeeCollectionController : ControllerBase
    {
        private readonly IFeeCollectionService _feeCollectionService;
        private readonly ILogger<FeeCollectionController> _logger;

        public FeeCollectionController(IFeeCollectionService feeCollectionService, ILogger<FeeCollectionController> logger)
        {
            _feeCollectionService = feeCollectionService;
            _logger = logger;
        }

        [HttpPost("collect")]
        public async Task<ActionResult<CollectFeeResponseDto>> CollectApplicableFees([FromBody] CollectFeeRequestDto request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid CollectFeeRequestDto received in CollectApplicableFees method.");
                return BadRequest(ModelState);
            }

            try
            {
                var response = await _feeCollectionService.CollectFeeAsync(request, cancellationToken);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Argument error during fee collection in CollectApplicableFees.");
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation during fee collection in CollectApplicableFees.");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during fee collection in CollectApplicableFees.");
                return StatusCode(500, new { error = "An unexpected error occurred." });
            }
        }
    }
}
