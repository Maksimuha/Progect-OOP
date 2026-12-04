using Core.Shared;

namespace Core.Tests.ValueObjects;

public sealed class EntityTimeTests
{
    private static readonly DateTime CreatedAt = new(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime UpdatedAt = CreatedAt.AddDays(1);

    [Fact]
    public void Constructor_CreatesActiveLifetimeWithUtcDates()
    {
        var before = DateTime.UtcNow;

        var time = new EntityTime();

        Assert.InRange(time.CreatedAt, before, DateTime.UtcNow);
        Assert.Equal(DateTimeKind.Utc, time.CreatedAt.Kind);
        Assert.Equal(time.CreatedAt, time.UpdatedAt);
        Assert.Null(time.DeletedAt);
        Assert.False(time.IsDeleted);
    }

    [Fact]
    public void Create_ValidDates_PreservesState()
    {
        var time = EntityTime.Create(CreatedAt, UpdatedAt);

        Assert.Equal(CreatedAt, time.CreatedAt);
        Assert.Equal(UpdatedAt, time.UpdatedAt);
        Assert.Null(time.DeletedAt);
        Assert.False(time.IsDeleted);
    }

    [Fact]
    public void Create_DeletedAt_PreservesArchivedState()
    {
        var time = EntityTime.Create(CreatedAt, UpdatedAt, UpdatedAt);

        Assert.True(time.IsDeleted);
        Assert.Equal(UpdatedAt, time.DeletedAt);
    }

    [Fact]
    public void Create_EqualDates_Succeeds()
    {
        var time = EntityTime.Create(CreatedAt, CreatedAt, CreatedAt);

        Assert.Equal(time.CreatedAt, time.UpdatedAt);
        Assert.Equal(time.CreatedAt, time.DeletedAt);
    }

    [Fact]
    public void Create_DefaultCreationDate_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => EntityTime.Create(default, UpdatedAt));
    }

    [Fact]
    public void Create_DefaultUpdateDate_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => EntityTime.Create(CreatedAt, default));
    }

    [Fact]
    public void Create_UpdateBeforeCreation_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => EntityTime.Create(CreatedAt, CreatedAt.AddTicks(-1)));
    }

    [Fact]
    public void Create_DeletionBeforeCreation_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => EntityTime.Create(CreatedAt, UpdatedAt, CreatedAt.AddTicks(-1)));
    }

    [Fact]
    public void Touch_ActiveLifetime_UpdatesOnlyUpdateDate()
    {
        var time = EntityTime.Create(CreatedAt, UpdatedAt);
        var before = DateTime.UtcNow;

        time.Touch();

        Assert.Equal(CreatedAt, time.CreatedAt);
        Assert.InRange(time.UpdatedAt, before, DateTime.UtcNow);
        Assert.False(time.IsDeleted);
    }

    [Fact]
    public void Touch_ArchivedLifetime_ThrowsWithoutChangingDates()
    {
        var time = EntityTime.Create(CreatedAt, UpdatedAt, UpdatedAt);

        Assert.Throws<InvalidOperationException>(() => time.Touch());

        Assert.Equal(CreatedAt, time.CreatedAt);
        Assert.Equal(UpdatedAt, time.UpdatedAt);
        Assert.Equal(UpdatedAt, time.DeletedAt);
    }

    [Fact]
    public void SoftDelete_ActiveLifetime_SetsDeletionAndUpdateDates()
    {
        var time = EntityTime.Create(CreatedAt, UpdatedAt);
        var before = DateTime.UtcNow;

        time.SoftDelete();

        Assert.True(time.IsDeleted);
        Assert.Equal(CreatedAt, time.CreatedAt);
        Assert.NotNull(time.DeletedAt);
        Assert.InRange(time.DeletedAt.Value, before, DateTime.UtcNow);
        Assert.Equal(time.DeletedAt, time.UpdatedAt);
    }

    [Fact]
    public void SoftDelete_AlreadyArchived_IsIdempotent()
    {
        var time = EntityTime.Create(CreatedAt, UpdatedAt, UpdatedAt);

        time.SoftDelete();

        Assert.Equal(UpdatedAt, time.UpdatedAt);
        Assert.Equal(UpdatedAt, time.DeletedAt);
    }

    [Fact]
    public void Restore_ArchivedLifetime_ClearsDeletionAndUpdatesTime()
    {
        var time = EntityTime.Create(CreatedAt, UpdatedAt, UpdatedAt);
        var before = DateTime.UtcNow;

        time.Restore();

        Assert.False(time.IsDeleted);
        Assert.Null(time.DeletedAt);
        Assert.Equal(CreatedAt, time.CreatedAt);
        Assert.InRange(time.UpdatedAt, before, DateTime.UtcNow);
    }

    [Fact]
    public void Restore_ActiveLifetime_DoesNotChangeDates()
    {
        var time = EntityTime.Create(CreatedAt, UpdatedAt);

        time.Restore();

        Assert.Equal(CreatedAt, time.CreatedAt);
        Assert.Equal(UpdatedAt, time.UpdatedAt);
        Assert.Null(time.DeletedAt);
    }

    [Fact]
    public void Restore_AllowsTouchAfterArchiving()
    {
        var time = EntityTime.Create(CreatedAt, UpdatedAt, UpdatedAt);

        time.Restore();
        time.Touch();

        Assert.False(time.IsDeleted);
        Assert.True(time.UpdatedAt >= UpdatedAt);
    }
}