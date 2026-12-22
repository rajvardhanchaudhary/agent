using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SuratHealthManagement.Dtos
{
    public class ClinicalProblemRequestDto
    {
        [Required]
        public Guid PatientId { get; set; }

        private string _problemType;

        [Required]
        [MaxLength(250)]
        public string ProblemType
        {
            get => _problemType;
            set => _problemType = SanitizeInput(value);
        }

        private string _description;

        [Required]
        [MaxLength(500)]
        public string Description
        {
            get => _description;
            set => _description = SanitizeInput(value);
        }

        private string _outcome;

        [MaxLength(500)]
        public string Outcome
        {
            get => _outcome;
            set => _outcome = string.IsNullOrWhiteSpace(value) ? null : SanitizeInput(value);
        }

        private string SanitizeInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            // Basic sanitization e.g. remove script tags
            string withoutScripts = Regex.Replace(input, "<script.*?</script>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            return withoutScripts.Trim();
        }
    }
}
