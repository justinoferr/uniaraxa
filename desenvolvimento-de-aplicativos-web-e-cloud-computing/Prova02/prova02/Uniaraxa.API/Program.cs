using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;
using Uniaraxa.Infra.Repositories;
using Uniaraxa.Service.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not configured.");

DatabaseInitializer.Initialize(connectionString);

builder.Services.AddScoped<IInstrumentRepository>(_ => new InstrumentRepository(connectionString));
builder.Services.AddScoped<IInstrumentService, InstrumentService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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