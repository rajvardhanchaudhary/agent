namespace SuratHealthManagementSystem.Dtos
{
    public class RegistrationResponseDto
    {
        // Omit internal integer RegistrationId to avoid exposing database IDs
        // Use a GUID or surrogate identifier if needed.
        public string RegistrationToken { get; set; } // New non-sequential ID or token for public use
        public string FullName { get; set; }
        public string RegistrationType { get; set; } // Online or WalkIn
        public string RegistrationDate { get; set; } // ISO 8601 string
    }
}
