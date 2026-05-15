using System.Data;
using EnergyFlow.API.Data;
using EnergyFlow.API.Entities;
using EnergyFlow.API.RabbitMQ;


namespace EnergyFlow.API.Services
{
    public class EnergyMarketService
    {
        private readonly AppDbContext? _context;
        private readonly ExternalEnergyApiService _externalApiService;
        private readonly RabbitMqProducer _rabbitMqProducer;

        public EnergyMarketService (AppDbContext context, ExternalEnergyApiService externalApiService, RabbitMqProducer rabbitMqProducer)
        {
            _context = context;
            _externalApiService = externalApiService;
            _rabbitMqProducer = rabbitMqProducer;
        }

        public async Task GenerateMockDataAsync()
        {
            var dto = await _externalApiService.GetEnergyMarketDataAsync();

            var data = new EnergyMarketData
            {
                MarketName = dto.MarketName,
                DataDate = dto.DataDate,
                Consumption = dto.Consumption,
                Price = dto.Price,
                Production = dto.Production,
                Currency = dto.Currency
            };

            await _context.EnergyMarketData.AddAsync(data);
            await _context.SaveChangesAsync();

            _rabbitMqProducer.SendMessage(
            $"Energy Price: {data.Price}");
        }
    }
}
