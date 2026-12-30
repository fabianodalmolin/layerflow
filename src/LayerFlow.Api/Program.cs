using LayerFlow.Application.Interfaces;
using LayerFlow.Application.Services;
using LayerFlow.Domain.Interfaces;
using LayerFlow.Infrastructure.Data;
using LayerFlow.Infrastructure.ExternalServices;
using LayerFlow.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Serviços da aplicação e conexão com o banco de dados
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();
builder.Services.AddScoped<IMaterialService, MaterialService>();
builder.Services.AddScoped<IImpressoraRepository, ImpressoraRepository>();
builder.Services.AddScoped<IImpressoraService, ImpressoraService>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();

builder.Services.AddHttpClient<IViaCepClient, ViaCepClient>(client =>
{
    var baseAddress = builder.Configuration["ViaCep:BaseAddress"] ?? "https://viacep.com.br/ws/";
    var timeoutSegundos = builder.Configuration.GetValue<int?>("ViaCep:TimeoutSegundos") ?? 5;
    client.BaseAddress = new Uri(baseAddress);
    client.Timeout = TimeSpan.FromSeconds(timeoutSegundos);
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Pipeline de requisições HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
