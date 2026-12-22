using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SuratHealthManagement.Modules.PatientRecords.DTOs;
using SuratHealthManagement.Modules.PatientRecords.Services.Interfaces;
using System.Collections.Generic;

namespace SuratHealthManagement.Modules.PatientRecords.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Doctor")]
    public class SOAPNotesController : ControllerBase
    {
        private readonly ISOAPNoteService _soapNoteService;
        private readonly ILogger<SOAPNotesController> _logger;

        public SOAPNotesController(ISOAPNoteService soapNoteService, ILogger<SOAPNotesController> logger)
        {
            _soapNoteService = soapNoteService;
            _logger = logger;
        }

        /// <summary>
        /// Accepts a POST request to add a SOAP note for a patient.
        /// </summary>
        /// <param name="request">SOAP note data</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Created SOAP note ID</returns>
        [HttpPost]
        public async Task<ActionResult<SOAPNoteResponseDto>> PostSOAPNoteAsync([FromBody] SOAPNoteRequestDto request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Received request to submit SOAP note for patientId: {PatientId}", request?.PatientId);

            if (request == null)
            {
                _logger.LogWarning("SOAPNoteRequestDto is null in PostSOAPNoteAsync.");
                return BadRequest("SOAPNoteRequestDto cannot be null.");
            }

            if (!ModelState.IsValid)
            {
                var errors = new List<string>();
                foreach (var value in ModelState.Values)
                {
                    foreach (var error in value.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }

                _logger.LogWarning("Model validation failed in PostSOAPNoteAsync for patientId: {PatientId}. Errors: {Errors}", request.PatientId, string.Join(", ", errors));

                return BadRequest(errors);
            }

            try
            {
                var result = await _soapNoteService.AddSOAPNoteAsync(request, cancellationToken);
                _logger.LogInformation("SOAP note created with ID: {SOAPNoteId} for patient {PatientId}", result.Id, request.PatientId);
                return CreatedAtAction(nameof(GetTreatmentSummaryAsync), new { patientId = request.PatientId }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding SOAP note for patientId: {PatientId}", request.PatientId);
                return StatusCode(500, "An error occurred while processing the SOAP note.");
            }
        }

        /// <summary>
        /// Gets a treatment summary for a patient based on their SOAP notes.
        /// </summary>
        /// <param name="patientId">Patient ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Treatment summary</returns>
        [HttpGet("treatment-summary")]
        [AllowAnonymous]
        public async Task<ActionResult<TreatmentSummaryResponseDto>> GetTreatmentSummaryAsync([FromQuery] Guid patientId, CancellationToken cancellationToken)
        {
            if (patientId == Guid.Empty)
            {
                _logger.LogWarning("GetTreatmentSummaryAsync called with empty patientId.");
                return BadRequest("Invalid patientId.");
            }

            try
            {
                var summary = await _soapNoteService.GetTreatmentSummaryAsync(patientId, cancellationToken);

                if (summary == null)
                {
                    _logger.LogInformation("No treatment summary found for patientId: {PatientId}", patientId);
                    return NotFound($"No treatment summary found for patientId {patientId}.");
                }

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching treatment summary for patientId: {PatientId}", patientId);
                return StatusCode(500, "An error occurred while retrieving the treatment summary.");
            }
        }
    }
}
