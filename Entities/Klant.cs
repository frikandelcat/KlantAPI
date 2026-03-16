using System.ComponentModel.DataAnnotations;

namespace KlantAPI.Entities
{
    public class Klant
    {
        public int Id { get; set; }
        public string Naam { get; set; }
        public string Email { get; set; }
        public int Leeftijd { get; set; }
        public List<Bestelling> Bestellingen { get; set; }
    }
}
