using System;

namespace SuratHealthManagement.DTOs.Patient
{
    public class PatientResponseDto
    {
        // Removed internal Id to avoid exposing sensitive identifiers
        // public int Id { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; } = null!;

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public string? Address { get; set; }

        // Removed UpdatedBy to avoid exposing audit info
        public DateTime UpdatedAt { get; set; }

        // Removed UpdatedBy
        // public string UpdatedBy { get; set; } = null!;
    }
}
