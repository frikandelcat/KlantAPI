using System.ComponentModel.DataAnnotations;

namespace KlantAPI.Entities
{
    public class Bestelling
    {
        public int Id { get; set; }
        public string Omschrijving { get; set; }
        public double Bedrag { get; set; }
        public int KlantId { get; set; }
        public Klant Klant { get; set; }
    }
}
