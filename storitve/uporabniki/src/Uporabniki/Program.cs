using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using Uporabniki.Auth;
using Uporabniki.Config;
using Uporabniki.Data;
using Uporabniki.Models;
using Uporabniki.Repositories;
using Uporabniki.Services;

var builder = WebApplication.CreateBuilder(args);

// Napačna nastavitev ustavi storitev že ob zagonu
var nastavitve = Nastavitve.Preberi(builder.Configuration);

builder.Services.AddSingleton(nastavitve);
builder.Services.AddDbContext<UporabnikiDbContext>(moznosti => moznosti.UseNpgsql(nastavitve.PovezovalniNiz));

builder.Services.AddSingleton<IPasswordHasher<Uporabnik>, PasswordHasher<Uporabnik>>();
builder.Services.AddSingleton<IIzdajateljZetonov, IzdajateljZetonov>();
builder.Services.AddScoped<IUporabnikRepozitorij, UporabnikRepozitorij>();
builder.Services.AddScoped<IUporabnikServis, UporabnikServis>();
builder.Services.DodajPreverjanjeZetonov(nastavitve);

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
    var baza = obseg.ServiceProvider.GetRequiredService<UporabnikiDbContext>();
    await baza.Database.MigrateAsync();

    if (nastavitve.Admin is not null)
    {
        var servis = obseg.ServiceProvider.GetRequiredService<IUporabnikServis>();
        await servis.ZagotoviAdminaAsync(nastavitve.Admin, CancellationToken.None);
    }
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
app.UseSwaggerUI(moznosti => moznosti.SwaggerEndpoint("/openapi/v1.json", "Uporabniki"));
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
