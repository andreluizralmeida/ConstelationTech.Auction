using Auction.Domain.Interfaces;
using Auction.LotService.Infrastructure;
using Auction.LotService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<LotService>();
builder.Services.AddSingleton<PartnerService>();
builder.Services.AddSingleton<IBroadcastService, BroadcastService>();

builder.Services.AddHttpClient<IVehicleService, VehicleServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["VehicleServiceUrl"]);
});

builder.Services.AddHttpClient<IAuctionService, AuctionServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["AuctionServiceUrl"]);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();