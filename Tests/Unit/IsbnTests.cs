using CORE.Utils;

namespace Tests.Unit;

public class IsbnTests
{
    [Theory]
    [InlineData("9789753638029")]
    [InlineData("978-975-363-802-9")]
    [InlineData("080442957X")]
    public void GecerliIsbnKabulEdilir(string isbn)
    {
        var attribute = new IsbnAttribute();

        Assert.True(attribute.IsValid(isbn));
    }

    [Theory]
    [InlineData("1001")]
    [InlineData("abc-gecersiz")]
    [InlineData("9789753638020")]
    public void GecersizIsbnReddedilir(string isbn)
    {
        var attribute = new IsbnAttribute();

        Assert.False(attribute.IsValid(isbn));
    }

    [Fact]
    public void TireVeBosluklarSilinir()
    {
        Assert.Equal("9789753638029", IsbnAttribute.Normalize("978-975 363-802-9"));
    }
}
