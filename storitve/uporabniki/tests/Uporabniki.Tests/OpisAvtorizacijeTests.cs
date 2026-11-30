using System.Net.Http.Json;
using System.Text.Json;

namespace Uporabniki.Tests;

[Collection(TestnaZbirka.Ime)]
public class OpisAvtorizacijeTests(TestnaAplikacija aplikacija)
{
    [Theory]
    [InlineData("/uporabniki", "get", true)]
    [InlineData("/uporabniki", "delete", true)]
    [InlineData("/uporabniki/{id}", "get", true)]
    [InlineData("/uporabniki/{id}", "put", true)]
    [InlineData("/uporabniki/{id}", "delete", true)]
    [InlineData("/uporabniki/{id}/geslo", "put", true)]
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

    [Theory]
    [InlineData("get")]
    [InlineData("post")]
    [InlineData("put")]
    [InlineData("delete")]
    public async Task OpenApi_VsebujeVsajDveOperacijiVsakeMetode(string metoda)
    {
        var odjemalec = aplikacija.CreateClient();

        var dokument = await odjemalec.GetFromJsonAsync<JsonElement>("/openapi/v1.json");

        var stevilo = dokument.GetProperty("paths")
            .EnumerateObject()
            .Count(pot => pot.Value.TryGetProperty(metoda, out _));

        Assert.True(stevilo >= 2, $"Metoda {metoda} ima samo {stevilo} operacij.");
    }
}
