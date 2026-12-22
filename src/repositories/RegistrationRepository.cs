using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Surat.eHealthSystem.Data;
using Surat.eHealthSystem.Models.Entities;

namespace Surat.eHealthSystem.Repositories
{
    public class RegistrationRepository : IRegistrationRepository
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<RegistrationRepository> _logger;

        public RegistrationRepository(AppDbContext dbContext, ILogger<RegistrationRepository> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<Registration> AddAsync(Registration registration, CancellationToken cancellationToken)
        {
            if (registration == null) throw new ArgumentNullException(nameof(registration));

            try
            {
                await _dbContext.Registrations.AddAsync(registration, cancellationToken).ConfigureAwait(false);
                await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                _logger.LogInformation("Registration added with Id {RegistrationId}, PatientName {PatientName}", registration.Id, registration.PatientName);
                return registration;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding registration for PatientName {PatientName}", registration.PatientName);
                throw;
            }
        }
    }
}
