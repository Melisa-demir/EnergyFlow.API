using System.Data;
using EnergyFlow.API.Data;
using EnergyFlow.API.DTOs;
using EnergyFlow.API.Entities;
using EnergyFlow.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace EnergyFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnergyMarketController : ControllerBase
    {
        private readonly AppDbContext? _context;
        private readonly EnergyMarketService? _service;

        public EnergyMarketController(AppDbContext context,
            EnergyMarketService service)
        {
            _context = context;
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Add (EnergyMarketDataDto dto)
        {
            var entity = new EnergyMarketData
            {
                MarketName = dto.MarketName,
                DataDate = dto.DataDate,
                Price = dto.Price,
                Consumption = dto.Consumption,
                Production = dto.Production,
                Currency = dto.Currency
            };

            await _context .EnergyMarketData.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Ok("Energy market data saved to database successfully.");
        }

        [HttpGet]
        public async Task<IActionResult> Get() 
        {
            var data = await _context.EnergyMarketData
                .OrderByDescending(x => x.DataDate)
                .ToListAsync();

            return Ok(data);
        }
        [HttpPost("generate")]
        public async Task<IActionResult> GenerateMockData()
        {
            await _service.GenerateMockDataAsync();
            return Ok("Mock energy data generated.");
        }
        [HttpGet("daily-summary")]
        public async Task <IActionResult> GetDailySummer()
        {
            var summary = await _context.EnergyMarketData
                .GroupBy(x => x.DataDate.Date)
                .Select(g=>new
                {
                    Date = g.Key,
                    AveragePrice = g.Sum(x => x.Price),
                    TotalConsumption = g.Sum(x => x.Consumption),
                    TotalProduction = g.Sum(x => x.Production),
                    RecordCount = g.Count()
                })
                .OrderByDescending(x => x.Date)
                .ToListAsync();
            return Ok(summary);
        }
    }
}
