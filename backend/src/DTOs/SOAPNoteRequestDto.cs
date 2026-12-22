using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SuratHealthManagement.Modules.PatientRecords.DTOs
{
    public class SOAPNoteRequestDto
    {
        [Required]
        public Guid PatientId { get; set; }

        private string _subjective;

        [Required]
        [MaxLength(2000)]
        public string Subjective {
            get => _subjective;
            set => _subjective = SanitizeInput(value);
        }

        private string _objective;

        [Required]
        [MaxLength(2000)]
        public string Objective {
            get => _objective;
            set => _objective = SanitizeInput(value);
        }

        private string _assessment;

        [Required]
        [MaxLength(2000)]
        public string Assessment {
            get => _assessment;
            set => _assessment = SanitizeInput(value);
        }

        private string _plan;

        [Required]
        [MaxLength(2000)]
        public string Plan {
            get => _plan;
            set => _plan = SanitizeInput(value);
        }

        private string SanitizeInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            // Basic sanitization to remove script tags and potential XSS vectors
            // More comprehensive sanitization can be added with a library

            string withoutScripts = Regex.Replace(input, "<script.*?</script>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);

            // Further remove potentially dangerous tags if needed

            return withoutScripts.Trim();
        }
    }
}
