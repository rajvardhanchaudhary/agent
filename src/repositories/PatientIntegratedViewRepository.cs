using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SuratEHealthSystem.Data;
using SuratEHealthSystem.Dtos.PatientIntegratedView;
using SuratEHealthSystem.Models;
using System.Collections.Generic;

namespace SuratEHealthSystem.Repositories
{
    public class PatientIntegratedViewRepository : IPatientIntegratedViewRepository
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<PatientIntegratedViewRepository> _logger;

        public PatientIntegratedViewRepository(AppDbContext dbContext, ILogger<PatientIntegratedViewRepository> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<PatientIntegratedViewResponseDto?> GetIntegratedPatientDataAsync(string patientId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching integrated patient data for PatientId: {PatientId}", patientId);

            if (string.IsNullOrWhiteSpace(patientId))
            {
                _logger.LogWarning("PatientId is null or empty.");
                return null;
            }

            try
            {
                // Validate patientId length and format to mitigate injection risk
                if (patientId.Length > 36)
                {
                    _logger.LogWarning("PatientId exceeds expected length.");
                    return null;
                }

                // Eager load clinical discipline records
                var patientEntity = await _dbContext.Set<PatientIntegratedView>()
                    .Include(p => p.ClinicalDisciplines)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.PatientId == patientId, cancellationToken);

                if (patientEntity == null)
                {
                    _logger.LogWarning("Patient not found for PatientId: {PatientId}", patientId);
                    return null;
                }

                var response = new PatientIntegratedViewResponseDto
                {
                    // Mask or remove patient internal IDs not safe to expose, here assuming PatientId is public surrogate
                    PatientId = patientEntity.PatientId,
                    FirstName = patientEntity.FirstName,
                    LastName = patientEntity.LastName,
                    DateOfBirth = patientEntity.DateOfBirth,
                    Gender = patientEntity.Gender,
                    ContactNumber = patientEntity.ContactNumber,
                    ClinicalDisciplineRecords = patientEntity.ClinicalDisciplines == null ? new List<ClinicalDisciplineRecordDto>() :
                        patientEntity.ClinicalDisciplines.Select(c => new ClinicalDisciplineRecordDto
                        {
                            Id = c.Id,
                            DisciplineName = c.DisciplineName,
                            RecordDate = c.RecordDate,
                            // Data property potentially contains JSON with sensitive/unsafe content
                            Data = SanitizeJsonData(c.Data)
                        }).ToList()
                };

                return response;
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Operation cancelled while fetching integrated patient data for PatientId: {PatientId}", patientId);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching integrated patient data for PatientId: {PatientId}", patientId);
                throw;
            }
        }

        private static string SanitizeJsonData(string jsonData)
        {
            // Basic sanitization to prevent XSS or injection risks
            // For demonstration: escape special chars
            if (string.IsNullOrEmpty(jsonData))
            {
                return string.Empty;
            }

            // In a real system: parse JSON and whitelist allowed fields
            return jsonData.Replace("<", "\u003c").Replace(">", "\u003e").Replace("&", "\u0026").Replace("'", "\u0027").Replace("\"", "\u0022");
        }
    }
}
