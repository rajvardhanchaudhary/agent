using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SuratEHealthSystem.Dtos.SoapNote;
using SuratEHealthSystem.Models.Entities;
using SuratEHealthSystem.Repositories.Interfaces;
using SuratEHealthSystem.Services.Interfaces;

namespace SuratEHealthSystem.Services
{
    public class SoapNoteService : ISoapNoteService
    {
        private readonly ISoapNoteRepository _soapNoteRepository;
        private readonly ITreatmentSummaryRepository _treatmentSummaryRepository;
        private readonly IDischargeSummaryRepository _dischargeSummaryRepository;
        private readonly ILogger<SoapNoteService> _logger;

        public SoapNoteService(ISoapNoteRepository soapNoteRepository,
            ITreatmentSummaryRepository treatmentSummaryRepository,
            IDischargeSummaryRepository dischargeSummaryRepository,
            ILogger<SoapNoteService> logger)
        {
            _soapNoteRepository = soapNoteRepository ?? throw new ArgumentNullException(nameof(soapNoteRepository));
            _treatmentSummaryRepository = treatmentSummaryRepository ?? throw new ArgumentNullException(nameof(treatmentSummaryRepository));
            _dischargeSummaryRepository = dischargeSummaryRepository ?? throw new ArgumentNullException(nameof(dischargeSummaryRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<SoapNoteResponseDto> CreateOrUpdateSoapNoteAsync(SoapNoteRequestDto dto, Guid userId, CancellationToken cancellationToken)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            _logger.LogInformation("Creating or updating SOAP note for EncounterId: {EncounterId} by UserId: {UserId}", dto.EncounterId, userId);

            try
            {
                SoapNote existingNote = await _soapNoteRepository.GetByEncounterIdAsync(dto.EncounterId, cancellationToken);
                if (existingNote == null)
                {
                    var newNote = new SoapNote
                    {
                        Id = Guid.NewGuid(),
                        EncounterId = dto.EncounterId,
                        Subjective = dto.Subjective,
                        Objective = dto.Objective,
                        Assessment = dto.Assessment,
                        Plan = dto.Plan,
                        CreatedAt = DateTime.UtcNow,
                        CreatedByUserId = userId
                    };

                    await _soapNoteRepository.AddAsync(newNote, cancellationToken);
                    await GenerateAndSaveSummariesAsync(newNote, userId, cancellationToken);

                    return MapToResponseDto(newNote);
                }
                else
                {
                    existingNote.Subjective = dto.Subjective;
                    existingNote.Objective = dto.Objective;
                    existingNote.Assessment = dto.Assessment;
                    existingNote.Plan = dto.Plan;
                    // Note: keep CreatedAt and CreatedByUserId unchanged

                    await _soapNoteRepository.UpdateAsync(existingNote, cancellationToken);
                    await GenerateAndSaveSummariesAsync(existingNote, userId, cancellationToken);

                    return MapToResponseDto(existingNote);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateOrUpdateSoapNoteAsync for EncounterId: {EncounterId}, UserId: {UserId}", dto.EncounterId, userId);
                throw;
            }
        }

        private async Task GenerateAndSaveSummariesAsync(SoapNote note, Guid userId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Generating treatment and discharge summaries for SoapNote Id: {Id}", note.Id);

            var treatmentSummaryText = GenerateTreatmentSummaryText(note);
            var dischargeSummaryText = GenerateDischargeSummaryText(note);

            try
            {
                var existingTreatmentSummary = await _treatmentSummaryRepository.GetByEncounterIdAsync(note.EncounterId, cancellationToken);
                if (existingTreatmentSummary == null)
                {
                    var treatmentSummary = new TreatmentSummary
                    {
                        Id = Guid.NewGuid(),
                        EncounterId = note.EncounterId,
                        SummaryText = treatmentSummaryText,
                        GeneratedAt = DateTime.UtcNow,
                        GeneratedByUserId = userId
                    };
                    await _treatmentSummaryRepository.AddAsync(treatmentSummary, cancellationToken);
                }
                else
                {
                    existingTreatmentSummary.SummaryText = treatmentSummaryText;
                    existingTreatmentSummary.GeneratedAt = DateTime.UtcNow;
                    existingTreatmentSummary.GeneratedByUserId = userId;
                    await UpdateTreatmentSummaryAsync(existingTreatmentSummary, cancellationToken);
                }

                var existingDischargeSummary = await _dischargeSummaryRepository.GetByEncounterIdAsync(note.EncounterId, cancellationToken);
                if (existingDischargeSummary == null)
                {
                    var dischargeSummary = new DischargeSummary
                    {
                        Id = Guid.NewGuid(),
                        EncounterId = note.EncounterId,
                        SummaryText = dischargeSummaryText,
                        GeneratedAt = DateTime.UtcNow,
                        GeneratedByUserId = userId
                    };
                    await _dischargeSummaryRepository.AddAsync(dischargeSummary, cancellationToken);
                }
                else
                {
                    existingDischargeSummary.SummaryText = dischargeSummaryText;
                    existingDischargeSummary.GeneratedAt = DateTime.UtcNow;
                    existingDischargeSummary.GeneratedByUserId = userId;
                    await UpdateDischargeSummaryAsync(existingDischargeSummary, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating or saving summaries for SoapNote Id: {Id}", note.Id);
                throw;
            }
        }

        private string GenerateTreatmentSummaryText(SoapNote note)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Treatment Summary:");
            sb.AppendLine("Assessment:");
            sb.AppendLine(note.Assessment);
            sb.AppendLine("Plan:");
            sb.AppendLine(note.Plan);
            return sb.ToString();
        }

        private string GenerateDischargeSummaryText(SoapNote note)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Discharge Summary:");
            sb.AppendLine("Subjective:");
            sb.AppendLine(note.Subjective);
            sb.AppendLine("Objective:");
            sb.AppendLine(note.Objective);
            sb.AppendLine("Plan:");
            sb.AppendLine(note.Plan);
            return sb.ToString();
        }

        private async Task UpdateTreatmentSummaryAsync(TreatmentSummary summary, CancellationToken cancellationToken)
        {
            try
            {
                var dbContext = (_treatmentSummaryRepository as TreatmentSummaryRepository)?._dbContext;
                if (dbContext != null)
                {
                    dbContext.TreatmentSummaries.Update(summary);
                    await dbContext.SaveChangesAsync(cancellationToken);
                }
                else
                {
                    _logger.LogWarning("TreatmentSummaryRepository does not expose DbContext, update not performed");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating treatment summary");
                throw;
            }
        }

        private async Task UpdateDischargeSummaryAsync(DischargeSummary summary, CancellationToken cancellationToken)
        {
            try
            {
                var dbContext = (_dischargeSummaryRepository as DischargeSummaryRepository)?._dbContext;
                if (dbContext != null)
                {
                    dbContext.DischargeSummaries.Update(summary);
                    await dbContext.SaveChangesAsync(cancellationToken);
                }
                else
                {
                    _logger.LogWarning("DischargeSummaryRepository does not expose DbContext, update not performed");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating discharge summary");
                throw;
            }
        }

        public async Task<TreatmentSummaryDto> GetTreatmentSummaryByEncounterIdAsync(Guid encounterId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Retrieving treatment summary for EncounterId: {EncounterId}", encounterId);
            var treatmentSummary = await _treatmentSummaryRepository.GetByEncounterIdAsync(encounterId, cancellationToken);
            if (treatmentSummary == null)
            {
                return null;
            }

            return new TreatmentSummaryDto
            {
                Id = treatmentSummary.Id,
                EncounterId = treatmentSummary.EncounterId,
                SummaryText = treatmentSummary.SummaryText,
                GeneratedAt = treatmentSummary.GeneratedAt,
                GeneratedByUserId = treatmentSummary.GeneratedByUserId
            };
        }

        public async Task<DischargeSummaryDto> GetDischargeSummaryByEncounterIdAsync(Guid encounterId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Retrieving discharge summary for EncounterId: {EncounterId}", encounterId);
            var dischargeSummary = await _dischargeSummaryRepository.GetByEncounterIdAsync(encounterId, cancellationToken);
            if (dischargeSummary == null)
            {
                return null;
            }

            return new DischargeSummaryDto
            {
                Id = dischargeSummary.Id,
                EncounterId = dischargeSummary.EncounterId,
                SummaryText = dischargeSummary.SummaryText,
                GeneratedAt = dischargeSummary.GeneratedAt,
                GeneratedByUserId = dischargeSummary.GeneratedByUserId
            };
        }

        private SoapNoteResponseDto MapToResponseDto(SoapNote note) => new SoapNoteResponseDto
        {
            Id = note.Id,
            EncounterId = note.EncounterId,
            Subjective = note.Subjective,
            Objective = note.Objective,
            Assessment = note.Assessment,
            Plan = note.Plan,
            CreatedAt = note.CreatedAt,
            CreatedByUserId = note.CreatedByUserId
        };
    }
}
