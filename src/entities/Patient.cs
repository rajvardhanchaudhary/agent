using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SuratHealthManagement.Entities
{
    public class Patient
    {
        [Key]
        public Guid PatientId { get; set; }  // Use GUID for external identifiers

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = null!;

        public DateTime AdmissionDate { get; set; }

        public string? Gender { get; set; }

        public int? Age { get; set; }

        public string? ContactNumber { get; set; }

        public string? EmergencyContactName { get; set; }

        public string? EmergencyContactNumber { get; set; }

        public DateTime RegisteredAt { get; set; }

        public bool IsEmergency { get; set; }

        // Navigation properties
        public ICollection<PatientDetail>? PatientDetails { get; set; }
    }
}
