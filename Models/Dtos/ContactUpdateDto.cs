namespace Contacts.Models.Dtos
{
    public class ContactUpdateDto
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public string? Phone { get; set; }
        public string? Company { get; set; }
        public string? Notes { get; set; }
    }
}