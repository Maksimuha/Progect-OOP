using Core.Shared;

namespace Core.Tests.Entities;

public sealed class LocationTests
{
    [Fact]
    public void Create_ValidValues_CreatesActiveLocation()
    {
        var name = TestData.Text("Офис");
        var address = TestData.Text("ул. Ленина, 1");
        var zone = TimeZonee.Create(TestData.Text("Europe/Moscow"));
        var before = DateTime.UtcNow;

        var location = Location.Create(name, address, zone);

        Assert.NotEqual(Guid.Empty, location.Id.Value);
        Assert.Equal(name, location.Name);
        Assert.Equal(address, location.Address);
        Assert.Equal(zone, location.TimeZone);
        Assert.False(location.LifeTime.IsDeleted);
        Assert.InRange(location.LifeTime.CreatedAt, before, DateTime.UtcNow);
    }

    [Theory]
    [InlineData("name")]
    [InlineData("address")]
    [InlineData("timeZone")]
    public void Create_RequiredValueIsNull_ThrowsArgumentException(string missingField)
    {
        var name = missingField == "name" ? null! : TestData.Text("Офис");
        var address = missingField == "address" ? null! : TestData.Text("Адрес");
        var zone = missingField == "timeZone" ? null! : TimeZonee.Create(TestData.Text("Europe/Moscow"));

        Assert.ThrowsAny<ArgumentException>(() => Location.Create(name, address, zone));
    }

    [Fact]
    public void Update_Name_ChangesOnlyNameAndUpdateDate()
    {
        var location = TestData.Location();
        var originalId = location.Id;
        var originalAddress = location.Address;
        var originalZone = location.TimeZone;
        var createdAt = location.LifeTime.CreatedAt;
        var before = DateTime.UtcNow;

        location.Update(name: TestData.Text("Склад"));

        Assert.Equal("Склад", location.Name.Value);
        Assert.Equal(originalId, location.Id);
        Assert.Equal(originalAddress, location.Address);
        Assert.Equal(originalZone, location.TimeZone);
        Assert.Equal(createdAt, location.LifeTime.CreatedAt);
        Assert.InRange(location.LifeTime.UpdatedAt, before, DateTime.UtcNow);
    }

    [Fact]
    public void Update_Address_ChangesOnlyAddress()
    {
        var location = TestData.Location();
        var originalName = location.Name;
        var originalZone = location.TimeZone;

        location.Update(address: TestData.Text("ул. Мира, 2"));

        Assert.Equal("ул. Мира, 2", location.Address.Value);
        Assert.Equal(originalName, location.Name);
        Assert.Equal(originalZone, location.TimeZone);
    }

    [Fact]
    public void Update_TimeZone_ChangesOnlyTimeZone()
    {
        var location = TestData.Location();
        var originalName = location.Name;
        var originalAddress = location.Address;

        location.Update(timeZone: TimeZonee.Create(TestData.Text("Europe/Moscow")));

        Assert.Equal("Europe/Moscow", location.TimeZone.Value.Value);
        Assert.Equal(originalName, location.Name);
        Assert.Equal(originalAddress, location.Address);
    }

    [Fact]
    public void Update_AllValues_ChangesAllValues()
    {
        var location = TestData.Location();

        location.Update(TestData.Text("Склад"), TestData.Text("Адрес склада"),
            TimeZonee.Create(TestData.Text("Europe/Moscow")));

        Assert.Equal("Склад", location.Name.Value);
        Assert.Equal("Адрес склада", location.Address.Value);
        Assert.Equal("Europe/Moscow", location.TimeZone.Value.Value);
    }

    [Fact]
    public void Update_NoArguments_DoesNotChangeStateOrDate()
    {
        var location = TestData.Location();
        var name = location.Name;
        var address = location.Address;
        var zone = location.TimeZone;
        var updatedAt = location.LifeTime.UpdatedAt;

        location.Update();

        Assert.Equal(name, location.Name);
        Assert.Equal(address, location.Address);
        Assert.Equal(zone, location.TimeZone);
        Assert.Equal(updatedAt, location.LifeTime.UpdatedAt);
    }

    [Fact]
    public void Update_ArchivedLocation_ThrowsWithoutChangingValues()
    {
        var location = TestData.Location();
        var name = location.Name;
        var address = location.Address;
        var zone = location.TimeZone;
        location.Archive();
        var updatedAt = location.LifeTime.UpdatedAt;

        Assert.Throws<InvalidOperationException>(() => location.Update(
            TestData.Text("Склад"), TestData.Text("Другой адрес"),
            TimeZonee.Create(TestData.Text("Europe/Moscow"))));

        Assert.Equal(name, location.Name);
        Assert.Equal(address, location.Address);
        Assert.Equal(zone, location.TimeZone);
        Assert.Equal(updatedAt, location.LifeTime.UpdatedAt);
    }

    [Fact]
    public void Archive_ActiveLocation_SoftDeletesLocation()
    {
        var location = TestData.Location();
        var id = location.Id;
        var createdAt = location.LifeTime.CreatedAt;

        location.Archive();

        Assert.True(location.LifeTime.IsDeleted);
        Assert.NotNull(location.LifeTime.DeletedAt);
        Assert.Equal(location.LifeTime.DeletedAt, location.LifeTime.UpdatedAt);
        Assert.Equal(id, location.Id);
        Assert.Equal(createdAt, location.LifeTime.CreatedAt);
    }

    [Fact]
    public void Archive_AlreadyArchived_DoesNotChangeDates()
    {
        var location = TestData.Location();
        location.Archive();
        var deletedAt = location.LifeTime.DeletedAt;

        location.Archive();

        Assert.Equal(deletedAt, location.LifeTime.DeletedAt);
        Assert.Equal(deletedAt, location.LifeTime.UpdatedAt);
    }

    [Fact]
    public void RestoreLifetime_ArchivedLocation_AllowsUpdatingAgain()
    {
        var location = TestData.Location();
        location.Archive();

        location.LifeTime.Restore();
        location.Update(name: TestData.Text("Новый офис"));

        Assert.False(location.LifeTime.IsDeleted);
        Assert.Equal("Новый офис", location.Name.Value);
    }
}