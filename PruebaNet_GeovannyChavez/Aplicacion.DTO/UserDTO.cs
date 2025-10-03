namespace Aplicacion.DTO
{
    public sealed record UserDTO
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
        public int TockenVersion { get; set; }
        public string? Profile { get; set; }
        public string? Chatperfliid { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
