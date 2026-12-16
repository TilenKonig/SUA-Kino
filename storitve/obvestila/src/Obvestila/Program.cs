using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using Obvestila.Auth;
using Obvestila.Belezenje;
using Obvestila.Config;
using Obvestila.Data;
using Obvestila.Repositories;
using Obvestila.Services;

var builder = WebApplication.CreateBuilder(args);

// Napačna nastavitev ustavi storitev že ob zagonu
var nastavitve = Nastavitve.Preberi(builder.Configuration);

builder.Services.AddSingleton(nastavitve);
builder.Services.AddDbContextPool<ObvestilaDbContext>(moznosti => moznosti.UseNpgsql(nastavitve.PovezovalniNiz));

builder.Services.AddScoped<IObvestiloRepozitorij, ObvestiloRepozitorij>();
builder.Services.AddScoped<IObvestiloServis, ObvestiloServis>();
builder.Services.DodajPreverjanjeZetonov(nastavitve);
builder.Services.DodajBelezenje();

// Napake validacije uporabljajo ista imena polj kot JSON
builder.Services.AddControllers(moznosti =>
    moznosti.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()));
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi(moznosti => moznosti.DodajOpisAvtorizacije());

var app = builder.Build();

// Zadošča za eno instanco storitve
await using (var obseg = app.Services.CreateAsyncScope())
{
    var baza = obseg.ServiceProvider.GetRequiredService<ObvestilaDbContext>();
    await baza.Database.MigrateAsync();
}

// Prvi v cevovodu, da zabeleži tudi 401, 403 in 500
app.UseMiddleware<BelezenjeKlicev>();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
app.UseSwaggerUI(moznosti => moznosti.SwaggerEndpoint("/openapi/v1.json", "Obvestila"));
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
