using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using INTECH.Context;
using INTECH.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true).AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
var constr =builder.Configuration.GetConnectionString("SqlConStr");

builder.Services.AddDbContextFactory<Contexto>(options =>
    options.UseSqlServer(constr));
builder.Services.AddTransient<ClientesService>();
builder.Services.AddTransient<ServiciosService>();
builder.Services.AddTransient<CategoriasServiciosService>();
builder.Services.AddTransient<ArticulosService>();
builder.Services.AddTransient<CategoriasArticulosService>();
builder.Services.AddTransient<ProveedoresService>();
builder.Services.AddTransient<EstadosSolicitudesService>();
builder.Services.AddTransient<MetodosPagoService>();
builder.Services.AddTransient<TiposComprobantesService>();
builder.Services.AddTransient<SolicitudesService>();
builder.Services.AddTransient<LevantamientosService>();
builder.Services.AddTransient<AgendasService>();
builder.Services.AddTransient<OrdenesTrabajoService>();
builder.Services.AddTransient<CotizacionesService>();
builder.Services.AddTransient<CobrosService>();
builder.Services.AddTransient<EntradasService>();
builder.Services.AddTransient<HistorialesService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
