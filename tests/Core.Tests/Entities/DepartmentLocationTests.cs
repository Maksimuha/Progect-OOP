namespace Core.Tests.Entities;

public sealed class DepartmentLocationTests
{
    [Fact]
    public void AttachLocation_ValidLocation_CreatesLinkWithDepartmentIdAndAddress()
    {
        var department = TestData.Department();
        var location = TestData.Location();

        var link = department.AttachLocation(location);

        Assert.Equal(department.Id, link.DepartmentId);
        Assert.Equal(location.Id, link.LocationId);
        Assert.Equal(location.Address, link.LocationName);
        Assert.False(link.LifeTime.IsDeleted);
    }

    [Fact]
    public void AttachLocation_SameId_ThrowsEvenWhenAddressHasChanged()
    {
        var department = TestData.Department();
        var location = TestData.Location();
        department.AttachLocation(location);
        location.Update(address: TestData.Text("Другой адрес"));

        var error = Assert.Throws<InvalidOperationException>(() => department.AttachLocation(location));

        Assert.Contains(location.Id.ToString(), error.Message);
    }

    [Fact]
    public void AttachLocation_DifferentIdAndSameAddress_Throws()
    {
        var department = TestData.Department();
        department.AttachLocation(TestData.Location("Офис", "Общий адрес"));
        var duplicate = TestData.Location("Склад", "Общий адрес");

        var error = Assert.Throws<InvalidOperationException>(() => department.AttachLocation(duplicate));

        Assert.Contains("Общий адрес", error.Message);
    }

    [Fact]
    public void AttachLocation_SameNameAndDifferentAddress_AllowsBothLinks()
    {
        var department = TestData.Department();
        var first = TestData.Location("Офис", "Адрес 1");
        var second = TestData.Location("Офис", "Адрес 2");

        var firstLink = department.AttachLocation(first);
        var secondLink = department.AttachLocation(second);

        Assert.NotEqual(firstLink.LocationId, secondLink.LocationId);
        Assert.Equal("Адрес 1", firstLink.LocationName.Value);
        Assert.Equal("Адрес 2", secondLink.LocationName.Value);
    }

    [Fact]
    public void AttachLocation_SameLocationInDifferentDepartments_IsAllowed()
    {
        var first = TestData.Department("Разработка", "development");
        var second = TestData.Department("Продажи", "sales");
        var location = TestData.Location();

        var firstLink = first.AttachLocation(location);
        var secondLink = second.AttachLocation(location);

        Assert.Equal(location.Id, firstLink.LocationId);
        Assert.Equal(location.Id, secondLink.LocationId);
        Assert.NotEqual(firstLink.DepartmentId, secondLink.DepartmentId);
    }

    [Fact]
    public void AttachLocation_Null_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => TestData.Department().AttachLocation(null!));
    }

    [Fact]
    public void AttachLocation_ArchivedLocation_Throws()
    {
        var location = TestData.Location();
        location.Archive();

        Assert.Throws<InvalidOperationException>(() => TestData.Department().AttachLocation(location));
    }

    [Fact]
    public void AttachLocation_ArchivedDepartment_Throws()
    {
        var department = TestData.Department();
        department.Archive();

        Assert.Throws<InvalidOperationException>(() => department.AttachLocation(TestData.Location()));
    }

    [Fact]
    public void AttachLocation_PreviouslyRejectedArchivedLocation_CanAttachAfterRestoring()
    {
        var department = TestData.Department();
        var location = TestData.Location();
        location.Archive();
        Assert.Throws<InvalidOperationException>(() => department.AttachLocation(location));

        location.LifeTime.Restore();
        var link = department.AttachLocation(location);

        Assert.Equal(location.Id, link.LocationId);
    }

    [Fact]
    public void AttachLocation_RejectedDuplicate_DoesNotReserveItsId()
    {
        var department = TestData.Department();
        department.AttachLocation(TestData.Location("Офис", "Общий адрес"));
        var rejected = TestData.Location("Склад", "Общий адрес");
        Assert.Throws<InvalidOperationException>(() => department.AttachLocation(rejected));

        rejected.Update(address: TestData.Text("Другой адрес"));
        var link = department.AttachLocation(rejected);

        Assert.Equal(rejected.Id, link.LocationId);
    }

    [Fact]
    public void Delete_ActiveLink_SoftDeletesLinkWithoutArchivingEntities()
    {
        var department = TestData.Department();
        var location = TestData.Location();
        var link = department.AttachLocation(location);

        link.Delete();

        Assert.True(link.LifeTime.IsDeleted);
        Assert.Equal(link.LifeTime.DeletedAt, link.LifeTime.UpdatedAt);
        Assert.False(department.LifeTime.IsDeleted);
        Assert.False(location.LifeTime.IsDeleted);
    }

    [Fact]
    public void Delete_AlreadyDeletedLink_DoesNotChangeDates()
    {
        var link = TestData.Department().AttachLocation(TestData.Location());
        link.Delete();
        var deletedAt = link.LifeTime.DeletedAt;

        link.Delete();

        Assert.Equal(deletedAt, link.LifeTime.DeletedAt);
        Assert.Equal(deletedAt, link.LifeTime.UpdatedAt);
    }
}