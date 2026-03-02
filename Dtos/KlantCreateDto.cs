using System.ComponentModel.DataAnnotations;

namespace KlantAPI.Dtos
{
    public class KlantCreateDto
    {
        [Required]
        public string Naam { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Leeftijd { get; set; }
    }
}
