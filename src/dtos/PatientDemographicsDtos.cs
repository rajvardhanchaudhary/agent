using System;
using System.ComponentModel.DataAnnotations;

namespace SuratEHealthSystem.Dtos.PatientDemographics
{
    public class PatientDemographicsRequestDto
    {
        private string _firstName = null!;
        private string _lastName = null!;
        private string _gender = null!;
        private string _contactNumber = null!;

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string FirstName 
        { 
            get => _firstName; 
            set => _firstName = value?.Trim() ?? string.Empty;
        }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string LastName 
        { 
            get => _lastName; 
            set => _lastName = value?.Trim() ?? string.Empty;
        }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [RegularExpression("male|female|other", ErrorMessage = "Gender must be male, female or other")]
        [StringLength(6)]
        public string Gender 
        { 
            get => _gender; 
            set => _gender = value?.Trim().ToLower() ?? string.Empty;
        }

        [Required]
        [StringLength(15, MinimumLength = 7)]
        [Phone]
        public string ContactNumber 
        { 
            get => _contactNumber;
            set => _contactNumber = value?.Trim() ?? string.Empty;
        }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [StringLength(50)]
        public string? Identifier { get; set; }
    }

    public class PatientDemographicsResponseDto
    {
        // Remove exposure of PatientId (GUID) to avoid leaking sensitive internal identifiers
        // Provide a surrogate or public identifier if needed (not shown here)

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; } = null!;

        public string ContactNumber { get; set; } = null!;

        public string? Email { get; set; }

        public string? Address { get; set; }

        public string? Identifier { get; set; }
    }
}
