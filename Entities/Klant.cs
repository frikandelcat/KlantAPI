using System.ComponentModel.DataAnnotations;

namespace KlantAPI.Entities
{
    public class Klant
    {
        public int Id { get; set; }
        [Required]
        public string Naam { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Range(0, 120)]
        public int Leeftijd { get; set; }
        public List<Bestelling> Bestellingen { get; set; }
    }
}
