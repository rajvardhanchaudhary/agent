using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SuratHealthManagement.Entities;
using SuratHealthManagement.Repositories.Interfaces;

namespace SuratHealthManagement.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<PatientRepository> _logger;

        public PatientRepository(AppDbContext context, ILogger<PatientRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IEnumerable<Patient>> SearchAsync(string firstName, string lastName, int? age, string phoneNumber, string email, DateTime? dateOfBirth, string gender, string medicalRecordNumber, CancellationToken cancellationToken, int pageNumber = 1, int pageSize = 50)
        {
            try
            {
                IQueryable<Patient> query = _context.Patients.AsNoTracking();

                if (!string.IsNullOrWhiteSpace(firstName))
                {
                    var sanitizedFirstName = firstName.Trim();
                    query = query.Where(p => EF.Functions.Like(p.FirstName, $"%{sanitizedFirstName}%"));
                }

                if (!string.IsNullOrWhiteSpace(lastName))
                {
                    var sanitizedLastName = lastName.Trim();
                    query = query.Where(p => EF.Functions.Like(p.LastName, $"%{sanitizedLastName}%"));
                }

                if (age.HasValue)
                {
                    var today = DateTime.Today;
                    var birthDateFrom = today.AddYears(-age.Value - 1).AddDays(1);
                    var birthDateTo = today.AddYears(-age.Value);
                    query = query.Where(p => p.DateOfBirth >= birthDateFrom && p.DateOfBirth <= birthDateTo);
                }

                if (!string.IsNullOrWhiteSpace(phoneNumber))
                {
                    var sanitizedPhone = phoneNumber.Trim();
                    query = query.Where(p => EF.Functions.Like(p.PhoneNumber, $"%{sanitizedPhone}%"));
                }

                if (!string.IsNullOrWhiteSpace(email))
                {
                    var sanitizedEmail = email.Trim();
                    query = query.Where(p => EF.Functions.Like(p.Email, $"%{sanitizedEmail}%"));
                }

                if (dateOfBirth.HasValue)
                {
                    query = query.Where(p => p.DateOfBirth.Date == dateOfBirth.Value.Date);
                }

                if (!string.IsNullOrWhiteSpace(gender))
                {
                    var sanitizedGender = gender.Trim();
                    query = query.Where(p => p.Gender == sanitizedGender);
                }

                if (!string.IsNullOrWhiteSpace(medicalRecordNumber))
                {
                    var sanitizedMRN = medicalRecordNumber.Trim();
                    query = query.Where(p => p.MedicalRecordNumber == sanitizedMRN);
                }

                // Apply ordering
                query = query.OrderBy(p => p.LastName).ThenBy(p => p.FirstName);

                // Apply pagination to prevent large result sets
                var skip = (pageNumber - 1) * pageSize;
                var results = await query.Skip(skip).Take(pageSize).ToListAsync(cancellationToken).ConfigureAwait(false);

                return results ?? new List<Patient>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during patient search.");
                throw;
            }
        }

        public async Task<Patient> GetByIdWithVisitsAsync(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                var patient = await _context.Patients
                    .Include(p => p.Visits)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == id, cancellationToken).ConfigureAwait(false);

                return patient;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting patient details with visits for ID: {PatientId}", id);
                throw;
            }
        }
    }
}
