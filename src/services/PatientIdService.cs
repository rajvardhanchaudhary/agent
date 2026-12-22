using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SuratEHealthSystem.PatientRegistration.DTOs;
using SuratEHealthSystem.PatientRegistration.Models.Entities;
using SuratEHealthSystem.PatientRegistration.Repositories;

namespace SuratEHealthSystem.PatientRegistration.Services
{
    public class PatientIdService : IPatientIdService
    {
        private readonly IPatientIdentifierRepository _patientIdentifierRepository;
        private readonly ILegacyIdMappingService _legacyIdMappingService;
        private readonly ILogger<PatientIdService> _logger;

        public PatientIdService(IPatientIdentifierRepository patientIdentifierRepository,
            ILegacyIdMappingService legacyIdMappingService,
            ILogger<PatientIdService> logger)
        {
            _patientIdentifierRepository = patientIdentifierRepository ?? throw new ArgumentNullException(nameof(patientIdentifierRepository));
            _legacyIdMappingService = legacyIdMappingService ?? throw new ArgumentNullException(nameof(legacyIdMappingService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<AssignPatientIdResponseDto> AssignUniquePatientIdAsync(AssignPatientIdRequestDto request, CancellationToken cancellationToken)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(request.LegacyPatientId)) throw new ArgumentException("LegacyPatientId must not be null or empty.", nameof(request.LegacyPatientId));
            if (string.IsNullOrWhiteSpace(request.FacilityCode)) throw new ArgumentException("FacilityCode must not be null or empty.", nameof(request.FacilityCode));

            _logger.LogInformation("AssignUniquePatientIdAsync called for LegacyId {LegacyId} and Facility {FacilityCode}", request.LegacyPatientId, request.FacilityCode);

            PatientIdentifier existingIdentifier = null;

            try
            {
                existingIdentifier = await _patientIdentifierRepository.GetByLegacyIdAndFacilityAsync(request.LegacyPatientId.Trim(), request.FacilityCode.Trim(), cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while retrieving existing PatientIdentifier for LegacyId {LegacyId} and Facility {FacilityCode}", request.LegacyPatientId, request.FacilityCode);
                throw;
            }

            if (existingIdentifier != null)
            {
                _logger.LogInformation("Existing patient identifier found for LegacyId {LegacyId}: {PatientId}", request.LegacyPatientId, existingIdentifier.UniquePatientId);
                return new AssignPatientIdResponseDto
                {
                    UniquePatientId = existingIdentifier.UniquePatientId,
                    RegisteredAtFacilityCode = existingIdentifier.FacilityCode
                };
            }

            string mappedUniqueId = null;

            try
            {
                mappedUniqueId = await _legacyIdMappingService.GetUniquePatientIdFromLegacyAsync(request.LegacyPatientId.Trim(), cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while mapping legacy patient ID {LegacyPatientId}", request.LegacyPatientId);
                throw;
            }

            if (!string.IsNullOrWhiteSpace(mappedUniqueId))
            {
                var mappedIdentifier = new PatientIdentifier
                {
                    UniquePatientId = mappedUniqueId.Trim(),
                    FacilityCode = request.FacilityCode.Trim(),
                    LegacyPatientId = request.LegacyPatientId.Trim(),
                    CreatedAt = DateTime.UtcNow
                };

                try
                {
                    await _patientIdentifierRepository.AddAsync(mappedIdentifier, cancellationToken);
                    _logger.LogInformation("Mapped existing unique patient ID {MappedUniqueId} for LegacyId {LegacyId} at facility {FacilityCode}", mappedUniqueId, request.LegacyPatientId, request.FacilityCode);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to add mapped patient identifier for LegacyId {LegacyPatientId}", request.LegacyPatientId);
                    throw;
                }

                return new AssignPatientIdResponseDto
                {
                    UniquePatientId = mappedUniqueId.Trim(),
                    RegisteredAtFacilityCode = request.FacilityCode.Trim()
                };
            }

            // No existing patient ID mapping found: generate new GUID-based unique lifelong patient ID
            var newPatientId = Guid.NewGuid().ToString("N").ToUpperInvariant();

            var newPatientIdentifier = new PatientIdentifier
            {
                UniquePatientId = newPatientId,
                FacilityCode = request.FacilityCode.Trim(),
                LegacyPatientId = request.LegacyPatientId.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                await _patientIdentifierRepository.AddAsync(newPatientIdentifier, cancellationToken);
                _logger.LogInformation("Assigned new unique patient ID {NewPatientId} to LegacyId {LegacyId} at facility {FacilityCode}", newPatientId, request.LegacyPatientId, request.FacilityCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add new patient identifier with UniquePatientId {UniquePatientId}", newPatientId);
                throw;
            }

            return new AssignPatientIdResponseDto
            {
                UniquePatientId = newPatientId,
                RegisteredAtFacilityCode = request.FacilityCode.Trim()
            };
        }
    }
}
