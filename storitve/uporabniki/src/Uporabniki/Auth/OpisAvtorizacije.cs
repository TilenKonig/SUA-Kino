using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Uporabniki.Auth;

public static class OpisAvtorizacije
{
    private const string Shema = "Bearer";

    // Swagger UI na podlagi tega ponudi gumb Authorize
    public static OpenApiOptions DodajOpisAvtorizacije(this OpenApiOptions moznosti)
    {
        moznosti.AddDocumentTransformer((dokument, _, _) =>
        {
            dokument.Components ??= new OpenApiComponents();
            dokument.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
            dokument.Components.SecuritySchemes[Shema] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Prilepite žeton iz prijave, brez besede Bearer."
            };

            return Task.CompletedTask;
        });

        // Žeton zahtevajo samo poti z [Authorize]
        moznosti.AddOperationTransformer((operacija, kontekst, _) =>
        {
            var metapodatki = kontekst.Description.ActionDescriptor.EndpointMetadata;

            if (!metapodatki.OfType<IAuthorizeData>().Any() || metapodatki.OfType<IAllowAnonymous>().Any())
                return Task.CompletedTask;

            operacija.Security ??= [];
            operacija.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(Shema, kontekst.Document)] = []
            });

            return Task.CompletedTask;
        });

        return moznosti;
    }
}
