using examenWeb3_2.Application.Ports;
using examenWeb3_2.Infrastructure.Adapters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register repositories as Singletons for in-memory storage (Hexagonal Architecture - Adapters)
builder.Services.AddSingleton<IMiembroRepository, MiembroInMemoryRepository>();
builder.Services.AddSingleton<ITareaRepository, TareaInMemoryRepository>();
builder.Services.AddSingleton<IPrioridadRepository, PrioridadInMemoryRepository>();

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

app.UseAuthorization();

app.MapControllers();

app.Run();
