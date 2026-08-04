using Microsoft.EntityFrameworkCore;
using Ordenes.BLL.Services;
using Ordenes.DAL.Data;
using Ordenes.DAL.Repositorios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<OrdenesDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "OrdenesConnection")));

builder.Services.AddScoped<IOrdenRepositorio, OrdenRepositorio>();

builder.Services.AddHttpClient<IOrdenService, OrdenService>(client =>
{
    string inventariosUrl =
        builder.Configuration["Apis:InventariosUrl"]
        ?? throw new InvalidOperationException(
            "No se configuró la URL de Inventarios.API.");

    client.BaseAddress = new Uri(inventariosUrl);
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