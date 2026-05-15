using EnergyFlow.API.DTOs;

namespace EnergyFlow.API.Services
{
    public class ExternalEnergyApiService
    {
        public async Task<EnergyMarketDataDto> GetEnergyMarketDataAsync()
        {
            await Task.Delay(500);

            var random = new Random();
            return new EnergyMarketDataDto
            {
                MarketName = "Turkey Electricity Market",
                DataDate = DateTime.Now,
                Price = random.Next(2000,4000),
                Consumption = random.Next(10000,20000),
                Production = random.Next(9000,19000),
                Currency = "TRY"
            };
        }
    }
}
