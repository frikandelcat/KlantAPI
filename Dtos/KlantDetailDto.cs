using KlantAPI.Entities;

namespace KlantAPI.Dtos
{
    public class KlantDetailDto
    {
        public int Id { get; set; }
        public string Naam { get; set; }
        public List<BestellingDto> Bestellingen { get; set; }
    }
}
