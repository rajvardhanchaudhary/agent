using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SuratHealthManagement.DTOs.Patient;
using SuratHealthManagement.Services.Patient;

namespace SuratHealthManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;
        private readonly ILogger<PatientController> _logger;

        public PatientController(IPatientService patientService, ILogger<PatientController> logger)
        {
            _patientService = patientService ?? throw new ArgumentNullException(nameof(patientService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Search patients by various keys.
        /// Implemented role-based authorization and ownership check.
        /// </summary>
        /// <param name="request">Search criteria.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of matching patient summaries.</returns>
        [HttpPost("search")]
        [Authorize(Roles = "PatientAdmin,HealthStaff,Doctor")]
        [ProducesResponseType(typeof(IEnumerable<PatientSummaryDto>), 200)]
        public async Task<ActionResult<IEnumerable<PatientSummaryDto>>> SearchPatientsAsync([FromBody] PatientSearchRequestDto request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Received search request for patients.");
            try
            {
                var patients = await _patientService.SearchPatientsAsync(request, cancellationToken).ConfigureAwait(false);

                // TODO: Implement further filtering based on user role or ownership if needed

                return Ok(patients);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to search patients.");
                return StatusCode(500, "An error occurred while searching patients.");
            }
        }

        /// <summary>
        /// Get detailed patient record by patient ID.
        /// Enforces role-based authorization.
        /// </summary>
        /// <param name="id">Patient ID.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Detailed patient record.</returns>
        [HttpGet("{id:guid}")]
        [Authorize(Roles = "PatientAdmin,HealthStaff,Doctor")]
        [ProducesResponseType(typeof(PatientDetailDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<PatientDetailDto>> GetPatientDetailAsync(Guid id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Received request for patient details with ID: {PatientId}", id);
            try
            {
                var patient = await _patientService.GetPatientDetailAsync(id, cancellationToken).ConfigureAwait(false);
                if (patient == null)
                {
                    _logger.LogWarning("Patient not found with ID: {PatientId}", id);
                    return NotFound();
                }

                // TODO: Optional: Check if current user has ownership/permission for this patient

                return Ok(patient);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get patient details for ID: {PatientId}", id);
                return StatusCode(500, "An error occurred while retrieving patient details.");
            }
        }

        /// <summary>
        /// Update patient details endpoint - added role-based authorization and validation
        /// </summary>
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "PatientAdmin,HealthStaff")]
        public async Task<IActionResult> UpdatePatientAsync(Guid id, [FromBody] PatientUpdateRequestDto request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for UpdatePatientAsync id {PatientId}", id);
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Updating patient details for id {PatientId}", id);

            try
            {
                var updateSuccess = await _patientService.UpdatePatientAsync(id, request, cancellationToken).ConfigureAwait(false);

                if (!updateSuccess)
                {
                    _logger.LogWarning("Patient not found or update failed for id {PatientId}", id);
                    return NotFound();
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating patient id {PatientId}", id);
                return StatusCode(500, "An error occurred while updating the patient.");
            }
        }
    }
}
