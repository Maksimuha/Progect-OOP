using Core.Shared;

namespace Core.Tests.ValueObjects;

public sealed class PositionIdTests
{
    [Theory]
    [InlineData("11111111-1111-1111-1111-111111111111")]
    [InlineData("f846519e-5bf3-489c-9c3d-4076a00ef505")]
    public void Constructor_NonEmptyGuid_PreservesValue(string text)
    {
        var guid = Guid.Parse(text);

        var id = new PositionId(guid);

        Assert.Equal(guid, id.Value);
        Assert.Equal(guid.ToString(), id.ToString());
        Guid converted = id;
        Assert.Equal(guid, converted);
    }

    [Fact]
    public void Constructor_EmptyGuid_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new PositionId(Guid.Empty));
    }

    [Fact]
    public void New_CreatesNonEmptyDistinctIds()
    {
        var first = PositionId.New();
        var second = PositionId.New();

        Assert.NotEqual(Guid.Empty, first.Value);
        Assert.NotEqual(Guid.Empty, second.Value);
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_SameGuid_AreEqual()
    {
        var guid = Guid.NewGuid();

        Assert.Equal(new PositionId(guid), new PositionId(guid));
    }
}