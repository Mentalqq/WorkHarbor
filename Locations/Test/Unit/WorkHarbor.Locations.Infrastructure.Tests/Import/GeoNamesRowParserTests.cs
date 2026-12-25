using WorkHarbor.Locations.Infrastructure.Import;

namespace WorkHarbor.Locations.Infrastructure.Tests.Import;

public class GeoNamesRowParserTests
{
    private static string Line(
        string asciiName = "Vinnytsia",
        string latitude = "49.23278",
        string longitude = "28.46806",
        string featureClass = "P",
        string featureCode = "PPLA",
        string countryCode = "UA",
        string admin1 = "30",
        string population = "372416",
        string timeZone = "Europe/Kyiv")
    {
        var fields = new string[19];
        Array.Fill(fields, "");
        fields[2] = asciiName;
        fields[4] = latitude;
        fields[5] = longitude;
        fields[6] = featureClass;
        fields[7] = featureCode;
        fields[8] = countryCode;
        fields[10] = admin1;
        fields[14] = population;
        fields[17] = timeZone;

        return string.Join('\t', fields);
    }

    [Fact]
    public void ParsePopulatedPlace_ValidRow_ReadsCoordinatesAndPopulation()
    {
        var row = GeoNamesRowParser.ParsePopulatedPlace(Line());

        Assert.NotNull(row);
        Assert.Equal("Vinnytsia", row.AsciiName);
        Assert.Equal("UA", row.CountryCode);
        Assert.Equal("30", row.Admin1Code);
        Assert.Equal("PPLA", row.FeatureCode);
        Assert.Equal("Europe/Kyiv", row.TimeZone);
        Assert.Equal(49.23278, row.Latitude);
        Assert.Equal(28.46806, row.Longitude);
        Assert.Equal(372416, row.Population);
    }

    [Fact]
    public void ParsePopulatedPlace_NegativeCoordinates_AreParsedWithTheInvariantCulture()
    {
        var row = GeoNamesRowParser.ParsePopulatedPlace(Line(latitude: "-33.86785", longitude: "-70.5"));

        Assert.NotNull(row);
        Assert.Equal(-33.86785, row.Latitude);
        Assert.Equal(-70.5, row.Longitude);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    public void ParsePopulatedPlace_UnknownPopulation_IsZero(string population)
    {
        var row = GeoNamesRowParser.ParsePopulatedPlace(Line(population: population));

        Assert.NotNull(row);
        Assert.Equal(0, row.Population);
    }

    [Theory]
    [InlineData("PPLH")]
    [InlineData("PPLQ")]
    [InlineData("PPLW")]
    [InlineData("PPLR")]
    [InlineData("PPLX")]
    public void ParsePopulatedPlace_ExcludedFeatureCode_ReturnsNull(string featureCode)
    {
        Assert.Null(GeoNamesRowParser.ParsePopulatedPlace(Line(featureCode: featureCode)));
    }

    [Fact]
    public void ParsePopulatedPlace_NotAPopulatedPlace_ReturnsNull()
    {
        Assert.Null(GeoNamesRowParser.ParsePopulatedPlace(Line(featureClass: "H", featureCode: "LK")));
    }

    [Theory]
    [InlineData("abc", "28.4")]
    [InlineData("49.2", "")]
    [InlineData("91", "28.4")]
    [InlineData("49.2", "181")]
    public void ParsePopulatedPlace_BadCoordinates_ReturnsNull(string latitude, string longitude)
    {
        Assert.Null(GeoNamesRowParser.ParsePopulatedPlace(Line(latitude: latitude, longitude: longitude)));
    }

    [Fact]
    public void ParsePopulatedPlace_MissingAdminCode_ReturnsNull()
    {
        Assert.Null(GeoNamesRowParser.ParsePopulatedPlace(Line(admin1: "")));
    }

    [Fact]
    public void ParsePopulatedPlace_TooFewColumns_ReturnsNull()
    {
        Assert.Null(GeoNamesRowParser.ParsePopulatedPlace("1\tName\tName"));
    }
}
