using System;
using System.Collections.Generic;

namespace SuratHealthManagement.DTOs.Patient
{
    public class PatientDetailDto
    {
        // Removed exposing internal Id
        // public Guid Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        // Masked MedicalRecordNumber
        public string MedicalRecordNumber { get; set; }

        public string GetMaskedMedicalRecordNumber()
        {
            if (string.IsNullOrEmpty(MedicalRecordNumber)) return string.Empty;
            if (MedicalRecordNumber.Length <= 4) return new string('*', MedicalRecordNumber.Length);
            return new string('*', MedicalRecordNumber.Length - 4) + MedicalRecordNumber[^4..];
        }

        public List<PatientVisitDto> Visits { get; set; }
    }

    public class PatientVisitDto
    {
        // Removed internal Id exposure
        // public Guid Id { get; set; }

        public DateTime VisitDate { get; set; }

        public string Diagnoses { get; set; }

        public string Treatment { get; set; }
    }
}
