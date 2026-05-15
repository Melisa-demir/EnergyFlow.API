namespace EnergyFlow.API.Entities
{
    public class EnergyMarketData
    {
        public int Id { get; set; }
        public string MarketName { get; set; } = string.Empty;
        public DateTime DataDate { get; set; }
        public decimal Price { get; set; }
        public decimal Consumption { get; set; }
        public decimal Production { get; set; }
        public string Currency { get; set; } = "TRY";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
