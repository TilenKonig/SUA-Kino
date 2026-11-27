using Obvestila.Config;

var builder = WebApplication.CreateBuilder(args);

// Napačna nastavitev ustavi storitev že ob zagonu
var nastavitve = Nastavitve.Preberi(builder.Configuration);

builder.Services.AddSingleton(nastavitve);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapOpenApi();
app.UseSwaggerUI(moznosti => moznosti.SwaggerEndpoint("/openapi/v1.json", "Obvestila"));
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
