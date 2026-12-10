namespace Uniaraxa.Domain.Entities
{
    public class Instrument
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public decimal Price { get; set; }
        public bool Active { get; set; }
    }
}