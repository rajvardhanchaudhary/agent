using System;

namespace SuratHealthManagement.DTOs.Patient
{
    public class PatientSummaryDto
    {
        // Removed exposing internal Id to avoid data leakage
        // public Guid Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; }

        // Masked MedicalRecordNumber partially
        public string MedicalRecordNumber { get; set; }

        public string GetMaskedMedicalRecordNumber()
        {
            if (string.IsNullOrEmpty(MedicalRecordNumber)) return string.Empty;
            if (MedicalRecordNumber.Length <= 4) return new string('*', MedicalRecordNumber.Length);
            return new string('*', MedicalRecordNumber.Length - 4) + MedicalRecordNumber[^4..];
        }
    }
}
