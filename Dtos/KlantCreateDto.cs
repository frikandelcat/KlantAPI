namespace KlantAPI.Dtos
{
    public class KlantCreateDto
    {
        public string Naam { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Leeftijd { get; set; }
    }
}
