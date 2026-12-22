using Core.Entities;
using Core.Shared;

namespace Core.Tests.Entities;

public sealed class DepartmentPositionTests
{
    [Fact]
    public void AttachPosition_ValidPosition_CreatesLinkWithDepartmentIdAndName()
    {
        var department = TestData.Department();
        var position = TestData.Position();

        var link = department.AttachPosition(position, false, false);

        Assert.Equal(department.Id, link.DepartmentId);
        Assert.Equal(position.Id, link.PositionId);
        Assert.Equal(position.Name, link.PositionName);
        Assert.False(link.LifeTime.IsDeleted);
    }

    [Fact]
    public void AttachPosition_SameId_ThrowsEvenWhenNameHasChanged()
    {
        var department = TestData.Department();
        var position = TestData.Position();
        department.AttachPosition(position, false, false);
        position.Update(name: TestData.Text("Архитектор"));

        var error = Assert.Throws<InvalidOperationException>(() =>
            department.AttachPosition(position, false, false));

        Assert.Contains(position.Id.ToString(), error.Message);
    }

    [Fact]
    public void AttachPosition_DifferentIdAndSameName_Throws()
    {
        var department = TestData.Department();
        department.AttachPosition(TestData.Position(), false, false);
        var duplicate = TestData.Position();

        var error = Assert.Throws<InvalidOperationException>(() =>
            department.AttachPosition(duplicate, false, false));

        Assert.Contains(duplicate.Name.Value, error.Message);
    }

    [Fact]
    public void AttachPosition_DifferentIdsAndNames_AllowsBothLinks()
    {
        var department = TestData.Department();
        var first = TestData.Position("Программист");
        var second = TestData.Position("Архитектор");

        var firstLink = department.AttachPosition(first, false, false);
        var secondLink = department.AttachPosition(second, false, false);

        Assert.NotEqual(firstLink.PositionId, secondLink.PositionId);
        Assert.Equal("Программист", firstLink.PositionName.Value);
        Assert.Equal("Архитектор", secondLink.PositionName.Value);
    }

    [Fact]
    public void AttachPosition_SamePositionInDifferentDepartments_IsAllowed()
    {
        var first = TestData.Department("Разработка", "development");
        var second = TestData.Department("Продажи", "sales");
        var position = TestData.Position();

        var firstLink = first.AttachPosition(position, false, false);
        var secondLink = second.AttachPosition(position, false, false);

        Assert.Equal(position.Id, firstLink.PositionId);
        Assert.Equal(position.Id, secondLink.PositionId);
        Assert.NotEqual(firstLink.DepartmentId, secondLink.DepartmentId);
    }

    [Fact]
    public void AttachPosition_Null_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            TestData.Department().AttachPosition(null!, false, false));
    }

    [Fact]
    public void AttachPosition_ArchivedPosition_Throws()
    {
        var position = TestData.Position();
        position.Archive();

        Assert.Throws<InvalidOperationException>(() =>
            TestData.Department().AttachPosition(position, false, false));
    }

    [Fact]
    public void AttachPosition_ArchivedDepartment_Throws()
    {
        var department = TestData.Department();
        department.Archive();

        Assert.Throws<InvalidOperationException>(() =>
            department.AttachPosition(TestData.Position(), false, false));
    }

    [Fact]
    public void AttachPosition_PreviouslyRejectedArchivedPosition_CanAttachAfterRestoring()
    {
        var department = TestData.Department();
        var position = TestData.Position();
        position.Archive();
        Assert.Throws<InvalidOperationException>(() => department.AttachPosition(position, false, false));

        position.LifeTime.Restore();
        var link = department.AttachPosition(position, false, false);

        Assert.Equal(position.Id, link.PositionId);
    }

    [Fact]
    public void AttachPosition_RejectedDuplicate_DoesNotReserveItsId()
    {
        var department = TestData.Department();
        department.AttachPosition(TestData.Position(), false, false);
        var rejected = TestData.Position();
        Assert.Throws<InvalidOperationException>(() => department.AttachPosition(rejected, false, false));

        rejected.Update(name: TestData.Text("Архитектор"));
        var link = department.AttachPosition(rejected, false, false);

        Assert.Equal(rejected.Id, link.PositionId);
    }

    [Fact]
    public void CreateLink_NullName_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            DepartmentPosition.Create(DepartmentId.New(), PositionId.New(), null!));
    }

    [Fact]
    public void Delete_ActiveLink_SoftDeletesLinkWithoutArchivingEntities()
    {
        var department = TestData.Department();
        var position = TestData.Position();
        var link = department.AttachPosition(position, false, false);

        link.Delete();

        Assert.True(link.LifeTime.IsDeleted);
        Assert.Equal(link.LifeTime.DeletedAt, link.LifeTime.UpdatedAt);
        Assert.False(department.LifeTime.IsDeleted);
        Assert.False(position.LifeTime.IsDeleted);
    }

    [Fact]
    public void Delete_AlreadyDeletedLink_DoesNotChangeDates()
    {
        var link = TestData.Department().AttachPosition(TestData.Position(), false, false);
        link.Delete();
        var deletedAt = link.LifeTime.DeletedAt;

        link.Delete();

        Assert.Equal(deletedAt, link.LifeTime.DeletedAt);
        Assert.Equal(deletedAt, link.LifeTime.UpdatedAt);
    }
}