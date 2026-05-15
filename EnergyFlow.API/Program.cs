using EnergyFlow.API.Hubs;
using EnergyFlow.API.Data;
using Microsoft.EntityFrameworkCore;
using EnergyFlow.API.Services;
using EnergyFlow.API.RabbitMQ;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<EnergyMarketService>();
builder.Services.AddHostedService<EnergyBackgroundService>();
builder.Services.AddScoped<ExternalEnergyApiService>();
builder.Services.AddSingleton<RabbitMqProducer>();
builder.Services.AddHostedService<RabbitMqConsumer>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:3001")
               .AllowAnyHeader()
               .AllowAnyMethod()
               .AllowCredentials();
    });
});
builder.Services.AddControllers();
builder.Services.AddSignalR();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowReactApp");
app.UseAuthorization();

app.MapControllers();
app.MapHub<StreamingHub>("/streamingHub");

app.Run();
