using System.ComponentModel.DataAnnotations;

namespace KlantAPI.Entities
{
    public class Bestelling
    {
        public int Id { get; set; }
        [Required]
        public string Omschrijving { get; set; }
        [Required]
        public double Bedrag { get; set; }
        [Required]
        public int KlantId { get; set; }
        public Klant Klant { get; set; }
    }
}
