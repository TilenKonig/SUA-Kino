using System.Net;

namespace Uporabniki.Tests;

[Collection(TestnaZbirka.Ime)]
public class HealthTests(TestnaAplikacija aplikacija)
{
    [Theory]
    [InlineData("/health")]
    [InlineData("/openapi/v1.json")]
    [InlineData("/swagger/index.html")]
    public async Task Pot_Vrne200(string pot)
    {
        var odjemalec = aplikacija.CreateClient();

        var odgovor = await odjemalec.GetAsync(pot);

        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);
    }
}
