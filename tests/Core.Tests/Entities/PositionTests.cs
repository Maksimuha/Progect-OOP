namespace Core.Tests.Entities;

public sealed class PositionTests
{
    [Fact]
    public void Create_ValidValues_CreatesActivePosition()
    {
        var name = TestData.Text("Программист");
        var description = TestData.Text("Разработка ПО");
        var before = DateTime.UtcNow;

        var position = Position.Create(name, description);

        Assert.NotEqual(Guid.Empty, position.Id.Value);
        Assert.Equal(name, position.Name);
        Assert.Equal(description, position.Description);
        Assert.False(position.LifeTime.IsDeleted);
        Assert.InRange(position.LifeTime.CreatedAt, before, DateTime.UtcNow);
    }

    [Theory]
    [InlineData("name")]
    [InlineData("description")]
    public void Create_RequiredValueIsNull_ThrowsArgumentException(string missingField)
    {
        var name = missingField == "name" ? null! : TestData.Text("Программист");
        var description = missingField == "description" ? null! : TestData.Text("Разработка ПО");

        Assert.ThrowsAny<ArgumentException>(() => Position.Create(name, description));
    }

    [Fact]
    public void Update_Name_ChangesOnlyNameAndUpdateDate()
    {
        var position = TestData.Position();
        var id = position.Id;
        var description = position.Description;
        var createdAt = position.LifeTime.CreatedAt;
        var before = DateTime.UtcNow;

        position.Update(name: TestData.Text("Архитектор"));

        Assert.Equal("Архитектор", position.Name.Value);
        Assert.Equal(description, position.Description);
        Assert.Equal(id, position.Id);
        Assert.Equal(createdAt, position.LifeTime.CreatedAt);
        Assert.InRange(position.LifeTime.UpdatedAt, before, DateTime.UtcNow);
    }

    [Fact]
    public void Update_Description_ChangesOnlyDescription()
    {
        var position = TestData.Position();
        var name = position.Name;

        position.Update(description: TestData.Text("Проектирование"));

        Assert.Equal(name, position.Name);
        Assert.Equal("Проектирование", position.Description.Value);
    }

    [Fact]
    public void Update_AllValues_ChangesAllValues()
    {
        var position = TestData.Position();

        position.Update(TestData.Text("Архитектор"), TestData.Text("Проектирование"));

        Assert.Equal("Архитектор", position.Name.Value);
        Assert.Equal("Проектирование", position.Description.Value);
    }

    [Fact]
    public void Update_NoArguments_DoesNotChangeStateOrDate()
    {
        var position = TestData.Position();
        var name = position.Name;
        var description = position.Description;
        var updatedAt = position.LifeTime.UpdatedAt;

        position.Update();

        Assert.Equal(name, position.Name);
        Assert.Equal(description, position.Description);
        Assert.Equal(updatedAt, position.LifeTime.UpdatedAt);
    }

    [Fact]
    public void Update_ArchivedPosition_ThrowsWithoutChangingValues()
    {
        var position = TestData.Position();
        var name = position.Name;
        var description = position.Description;
        position.Archive();
        var updatedAt = position.LifeTime.UpdatedAt;

        Assert.Throws<InvalidOperationException>(() =>
            position.Update(TestData.Text("Архитектор"), TestData.Text("Проектирование")));

        Assert.Equal(name, position.Name);
        Assert.Equal(description, position.Description);
        Assert.Equal(updatedAt, position.LifeTime.UpdatedAt);
    }

    [Fact]
    public void Archive_ActivePosition_SoftDeletesPosition()
    {
        var position = TestData.Position();
        var id = position.Id;
        var createdAt = position.LifeTime.CreatedAt;

        position.Archive();

        Assert.True(position.LifeTime.IsDeleted);
        Assert.NotNull(position.LifeTime.DeletedAt);
        Assert.Equal(position.LifeTime.DeletedAt, position.LifeTime.UpdatedAt);
        Assert.Equal(id, position.Id);
        Assert.Equal(createdAt, position.LifeTime.CreatedAt);
    }

    [Fact]
    public void Archive_AlreadyArchived_DoesNotChangeDates()
    {
        var position = TestData.Position();
        position.Archive();
        var deletedAt = position.LifeTime.DeletedAt;

        position.Archive();

        Assert.Equal(deletedAt, position.LifeTime.DeletedAt);
        Assert.Equal(deletedAt, position.LifeTime.UpdatedAt);
    }

    [Fact]
    public void RestoreLifetime_ArchivedPosition_AllowsUpdatingAgain()
    {
        var position = TestData.Position();
        position.Archive();

        position.LifeTime.Restore();
        position.Update(name: TestData.Text("Архитектор"));

        Assert.False(position.LifeTime.IsDeleted);
        Assert.Equal("Архитектор", position.Name.Value);
    }
}