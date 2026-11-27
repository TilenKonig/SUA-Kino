using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Uporabniki.Tests;

public class HealthTests(WebApplicationFactory<Program> tovarna) : IClassFixture<WebApplicationFactory<Program>>
{
    [Theory]
    [InlineData("/health")]
    [InlineData("/openapi/v1.json")]
    [InlineData("/swagger/index.html")]
    public async Task Pot_Vrne200(string pot)
    {
        var odjemalec = tovarna
            .WithWebHostBuilder(gostitelj =>
            {
                gostitelj.UseSetting("DATABASE_URL", "postgres://kino:geslo@localhost:5432/uporabniki_db");
                gostitelj.UseSetting("JWT_SECRET", "testna-skrivnost-dolga-vsaj-32-bajtov");
            })
            .CreateClient();

        var odgovor = await odjemalec.GetAsync(pot);

        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);
    }
}
