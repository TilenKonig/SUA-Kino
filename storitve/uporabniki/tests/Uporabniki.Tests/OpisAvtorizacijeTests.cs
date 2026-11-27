using System.Net.Http.Json;
using System.Text.Json;

namespace Uporabniki.Tests;

[Collection(TestnaZbirka.Ime)]
public class OpisAvtorizacijeTests(TestnaAplikacija aplikacija)
{
    [Theory]
    [InlineData("/uporabniki/{id}", "get", true)]
    [InlineData("/uporabniki/prijava", "post", false)]
    [InlineData("/uporabniki/registracija", "post", false)]
    public async Task OpenApi_ZetonZahtevajoSamoZascitenePoti(string pot, string metoda, bool zascitena)
    {
        var odjemalec = aplikacija.CreateClient();

        var dokument = await odjemalec.GetFromJsonAsync<JsonElement>("/openapi/v1.json");

        var shema = dokument.GetProperty("components").GetProperty("securitySchemes").GetProperty("Bearer");
        var operacija = dokument.GetProperty("paths").GetProperty(pot).GetProperty(metoda);

        Assert.Equal("bearer", shema.GetProperty("scheme").GetString());
        Assert.Equal(zascitena, operacija.TryGetProperty("security", out var zahteve));

        if (zascitena)
            Assert.True(zahteve[0].TryGetProperty("Bearer", out _));
    }
}
