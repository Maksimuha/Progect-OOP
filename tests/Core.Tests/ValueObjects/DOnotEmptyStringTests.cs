using Core.Shared;

namespace Core.Tests.ValueObjects;

public sealed class DOnotEmptyStringTests
{
    [Theory]
    [InlineData("Москва")]
    [InlineData("New York")]
    [InlineData("ул. Ленина, 1")]
    public void Create_ValidText_PreservesValue(string text)
    {
        var value = DOnotEmptyString.Create(text, 100);

        Assert.Equal(text, value.Value);
    }

    [Theory]
    [InlineData("🙂")]
    [InlineData("Отдел разработки 🙂")]
    [InlineData("echo hello")]
    [InlineData("admin admin")]
    public void Create_NonEmptyText_PreservesValue(string text)
    {
        var value = DOnotEmptyString.Create(text, 100);

        Assert.Equal(text, value.Value);
    }

    [Theory]
    [InlineData("  Москва  ", "Москва")]
    [InlineData("\tОфис\r\n", "Офис")]
    [InlineData("  New York ", "New York")]
    public void Create_SurroundingWhitespace_TrimsValue(string text, string expected)
    {
        Assert.Equal(expected, DOnotEmptyString.Create(text, 100).Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\r\n")]
    public void Create_EmptyText_ThrowsArgumentException(string text)
    {
        Assert.Throws<ArgumentException>(() => DOnotEmptyString.Create(text, 100));
    }

    [Fact]
    public void Create_Null_ThrowsArgumentException()
    {
        // Регрессия: null должен отклоняться валидацией до вызова Trim().
        Assert.ThrowsAny<ArgumentException>(() => DOnotEmptyString.Create(null!, 100));
    }

    [Theory]
    [InlineData("abc", 2)]
    [InlineData("a", 0)]
    [InlineData("a", -1)]
    public void Create_TextExceedsLimit_ThrowsArgumentException(string text, int size)
    {
        Assert.Throws<ArgumentException>(() => DOnotEmptyString.Create(text, size));
    }

    [Fact]
    public void Create_LengthEqualsLimit_Succeeds()
    {
        Assert.Equal("abc", DOnotEmptyString.Create("abc", 3).Value);
    }

    [Fact]
    public void Create_LimitIsAppliedAfterTrimming_Succeeds()
    {
        Assert.Equal("abc", DOnotEmptyString.Create(" abc ", 3).Value);
    }

    [Fact]
    public void Equality_SameNormalizedValue_AreEqual()
    {
        Assert.Equal(DOnotEmptyString.Create(" Office ", 10), DOnotEmptyString.Create("Office", 100));
    }

    [Fact]
    public void Equality_DifferentValues_AreNotEqual()
    {
        Assert.NotEqual(TestData.Text("Office"), TestData.Text("Warehouse"));
    }
}