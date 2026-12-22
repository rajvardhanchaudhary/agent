using System;
using System.Text.Json.Serialization;

namespace SuratHealthManagement.DTOs
{
    public class EmergencyRegistrationResponseDto
    {
        // Use GUID instead of int to prevent exposing internal DB keys
        [JsonPropertyName("patientId")]
        public Guid PatientId { get; set; }

        public string FullName { get; set; } = null!;

        public DateTime AdmissionDate { get; set; }

        public string? Gender { get; set; }

        public int? Age { get; set; }

        public string? ContactNumber { get; set; }

        public string? EmergencyContactName { get; set; }

        public string? EmergencyContactNumber { get; set; }

        public DateTime RegisteredAt { get; set; }
    }
}
