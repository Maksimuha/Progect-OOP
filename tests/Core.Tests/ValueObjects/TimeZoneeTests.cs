using Core.Shared;

namespace Core.Tests.ValueObjects;

public sealed class TimeZoneeTests
{
    [Theory]
    [InlineData("Asia/Novosibirsk")]
    [InlineData("Europe/Moscow")]
    [InlineData("America/New_York")]
    [InlineData("America/Argentina/Buenos_Aires")]
    [InlineData("Etc/GMT+3")]
    [InlineData("Etc/GMT-3")]
    public void Create_ValidFormat_PreservesValue(string timeZone)
    {
        var value = TimeZonee.Create(TestData.Text(timeZone));

        Assert.Equal(timeZone, value.Value.Value);
    }

    [Theory]
    [InlineData("Moscow")]
    [InlineData("Asia/")]
    [InlineData("/Moscow")]
    [InlineData("Asia//Moscow")]
    [InlineData("Asia/Mos cow")]
    [InlineData("123/Moscow")]
    [InlineData("Asia/Moscow!")]
    public void Create_InvalidFormat_ThrowsArgumentException(string timeZone)
    {
        Assert.Throws<ArgumentException>(() => TimeZonee.Create(TestData.Text(timeZone)));
    }

    [Fact]
    public void Create_Null_ThrowsArgumentException()
    {
        Assert.ThrowsAny<ArgumentException>(() => TimeZonee.Create(null!));
    }

    [Fact]
    public void Equality_SameValue_AreEqual()
    {
        Assert.Equal(TimeZonee.Create(TestData.Text("Europe/Moscow")),
            TimeZonee.Create(TestData.Text("Europe/Moscow")));
    }

    [Fact]
    public void Equality_DifferentValues_AreNotEqual()
    {
        Assert.NotEqual(TimeZonee.Create(TestData.Text("Europe/Moscow")),
            TimeZonee.Create(TestData.Text("Asia/Novosibirsk")));
    }
}