using System.ComponentModel.DataAnnotations;

namespace KlantAPI.Dtos
{
    public class KlantUpdateDto
    {
        [Required]
        public string Naam { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Leeftijd { get; set; }
    }
}
