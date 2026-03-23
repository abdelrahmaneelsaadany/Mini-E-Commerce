namespace Mini_E_Commerce.DTO
{
    public class AuthResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Token { get; set; }
        public string Role { get; set; } = string.Empty;
    }
}
