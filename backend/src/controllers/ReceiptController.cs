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
    [Route("api/v1/registrations")]
    [Authorize(Roles = "Registrar,Admin")]
    public class ReceiptController : ControllerBase
    {
        private readonly IReceiptService _receiptService;
        private readonly ILogger<ReceiptController> _logger;

        public ReceiptController(IReceiptService receiptService, ILogger<ReceiptController> logger)
        {
            _receiptService = receiptService;
            _logger = logger;
        }

        /// <summary>
        /// Prints registration receipt including barcode, patient ID, payment info and timestamp.
        /// </summary>
        /// <param name="registrationId">The Registration Id to print receipt for</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Receipt data</returns>
        [HttpGet("{registrationId:guid}/receipt")]
        [ProducesResponseType(typeof(PrintReceiptResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<PrintReceiptResponseDto>> PrintRegistrationReceiptAsync(Guid registrationId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Received request to print receipt for registration {RegistrationId}", registrationId);

            var receipt = await _receiptService.GenerateRegistrationReceiptAsync(registrationId, cancellationToken);

            if (receipt == null)
            {
                _logger.LogWarning("Receipt data not found for registration {RegistrationId}", registrationId);
                return NotFound();
            }

            return Ok(receipt);
        }
    }
}
