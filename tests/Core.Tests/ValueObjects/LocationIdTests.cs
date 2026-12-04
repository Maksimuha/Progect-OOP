using Core.Shared;

namespace Core.Tests.ValueObjects;

public sealed class LocationIdTests
{
    [Theory]
    [InlineData("11111111-1111-1111-1111-111111111111")]
    [InlineData("f846519e-5bf3-489c-9c3d-4076a00ef505")]
    public void Constructor_NonEmptyGuid_PreservesValue(string text)
    {
        var guid = Guid.Parse(text);

        var id = new LocationId(guid);

        Assert.Equal(guid, id.Value);
        Assert.Equal(guid.ToString(), id.ToString());
        Guid converted = id;
        Assert.Equal(guid, converted);
    }

    [Fact]
    public void Constructor_EmptyGuid_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new LocationId(Guid.Empty));
    }

    [Fact]
    public void New_CreatesNonEmptyDistinctIds()
    {
        var first = LocationId.New();
        var second = LocationId.New();

        Assert.NotEqual(Guid.Empty, first.Value);
        Assert.NotEqual(Guid.Empty, second.Value);
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_SameGuid_AreEqual()
    {
        var guid = Guid.NewGuid();

        Assert.Equal(new LocationId(guid), new LocationId(guid));
    }
}