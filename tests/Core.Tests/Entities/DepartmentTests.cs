using Core.Shared;

namespace Core.Tests.Entities;

public sealed class DepartmentTests
{
    [Fact]
    public void CreateRoot_ValidValues_CreatesActiveRoot()
    {
        var before = DateTime.UtcNow;

        var department = TestData.Department();

        Assert.NotEqual(Guid.Empty, department.Id.Value);
        Assert.Equal("Разработка", department.Name.Value);
        Assert.Equal("development", department.Identifier.Value);
        Assert.Null(department.ParentId);
        Assert.Equal("development", department.Path.Path);
        Assert.Equal(1, department.Path.Depth);
        Assert.False(department.LifeTime.IsDeleted);
        Assert.InRange(department.LifeTime.CreatedAt, before, DateTime.UtcNow);
    }

    [Fact]
    public void CreateChild_ActiveParent_AssignsParentAndPath()
    {
        var parent = TestData.Department();

        var child = Department.CreateChild(TestData.Text("Backend"), TestData.Text("backend"), parent);

        Assert.Equal(parent.Id, child.ParentId);
        Assert.NotEqual(parent.Id, child.Id);
        Assert.Equal("development.backend", child.Path.Path);
        Assert.Equal(2, child.Path.Depth);
        Assert.False(child.LifeTime.IsDeleted);
        Assert.Equal("development", parent.Path.Path);
    }

    [Fact]
    public void CreateChild_Grandchild_UsesEntireAncestorPath()
    {
        var root = TestData.Department();
        var child = Department.CreateChild(TestData.Text("Backend"), TestData.Text("backend"), root);

        var grandchild = Department.CreateChild(TestData.Text("API"), TestData.Text("api"), child);

        Assert.Equal(child.Id, grandchild.ParentId);
        Assert.Equal("development.backend.api", grandchild.Path.Path);
        Assert.Equal(3, grandchild.Path.Depth);
        Assert.True(grandchild.Path.IsDescendantOf(root.Path));
        Assert.True(grandchild.Path.IsDescendantOf(child.Path));
    }

    [Fact]
    public void CreateChild_NullParent_ThrowsArgumentException()
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            Department.CreateChild(TestData.Text("Backend"), TestData.Text("backend"), null!));
    }

    [Fact]
    public void CreateChild_ArchivedParent_ThrowsInvalidOperationException()
    {
        var parent = TestData.Department();
        parent.Archive();

        Assert.Throws<InvalidOperationException>(() =>
            Department.CreateChild(TestData.Text("Backend"), TestData.Text("backend"), parent));
    }

    [Fact]
    public void Create_SavedValues_PreservesIdentityHierarchyAndDates()
    {
        var id = DepartmentId.New();
        var parent = TestData.Department();
        var name = TestData.Text("Backend");
        var identifier = TestData.Text("backend");
        var path = parent.Path.AppendedChild(identifier);
        var createdAt = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var lifetime = EntityTime.Create(createdAt, createdAt.AddDays(1));

        var department = Department.Create(id, name, identifier, parent.Id, path, lifetime);

        Assert.Equal(id, department.Id);
        Assert.Equal(name, department.Name);
        Assert.Equal(identifier, department.Identifier);
        Assert.Equal(parent.Id, department.ParentId);
        Assert.Equal(path, department.Path);
        Assert.Equal(createdAt, department.LifeTime.CreatedAt);
        Assert.Equal(lifetime.UpdatedAt, department.LifeTime.UpdatedAt);
    }

    [Fact]
    public void Create_SavedArchivedValues_PreservesArchivedState()
    {
        var createdAt = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var deletedAt = createdAt.AddDays(1);
        var department = Department.Create(DepartmentId.New(), TestData.Text("Разработка"),
            TestData.Text("development"), null, TreePath.CreateRoot(TestData.Text("development")),
            EntityTime.Create(createdAt, deletedAt, deletedAt));

        Assert.True(department.LifeTime.IsDeleted);
        Assert.Equal(deletedAt, department.LifeTime.DeletedAt);
        Assert.Throws<InvalidOperationException>(() => department.Update(name: TestData.Text("Новое")));
    }

    [Fact]
    public void Create_EmptyId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Department.Create(default, TestData.Text("Разработка"),
            TestData.Text("development"), null, TreePath.CreateRoot(TestData.Text("development")), new EntityTime()));
    }

    [Theory]
    [InlineData("name")]
    [InlineData("identifier")]
    [InlineData("path")]
    [InlineData("lifeTime")]
    public void Create_RequiredValueIsNull_ThrowsArgumentNullException(string missingField)
    {
        var name = missingField == "name" ? null! : TestData.Text("Разработка");
        var identifier = missingField == "identifier" ? null! : TestData.Text("development");
        var path = missingField == "path" ? null! : TreePath.CreateRoot(TestData.Text("development"));
        var lifetime = missingField == "lifeTime" ? null! : new EntityTime();

        Assert.Throws<ArgumentNullException>(() =>
            Department.Create(DepartmentId.New(), name, identifier, null, path, lifetime));
    }

    [Fact]
    public void Update_Name_ChangesOnlyNameAndUpdateDate()
    {
        var department = TestData.Department();
        var id = department.Id;
        var identifier = department.Identifier;
        var path = department.Path;
        var createdAt = department.LifeTime.CreatedAt;
        var before = DateTime.UtcNow;

        department.Update(name: TestData.Text("Разработка ПО"));

        Assert.Equal("Разработка ПО", department.Name.Value);
        Assert.Equal(id, department.Id);
        Assert.Equal(identifier, department.Identifier);
        Assert.Equal(path, department.Path);
        Assert.Null(department.ParentId);
        Assert.Equal(createdAt, department.LifeTime.CreatedAt);
        Assert.InRange(department.LifeTime.UpdatedAt, before, DateTime.UtcNow);
    }

    [Fact]
    public void Update_Identifier_UpdatesMatchingPathSegment()
    {
        var department = TestData.Department();
        var name = department.Name;

        department.Update(identifier: TestData.Text("engineering"));

        Assert.Equal(name, department.Name);
        Assert.Equal("engineering", department.Identifier.Value);
        // Путь строится из Identifier, поэтому после изменения они должны согласовываться.
        Assert.Equal("engineering", department.Path.Path);
    }

    [Fact]
    public void Update_ChildIdentifier_ChangesOnlyLastSegment()
    {
        var parent = TestData.Department(identifier: "it");
        var child = Department.CreateChild(TestData.Text("Support"), TestData.Text("it"), parent);

        child.Update(identifier: TestData.Text("support"));

        Assert.Equal("it.support", child.Path.Path);
        Assert.Equal(2, child.Path.Depth);
        Assert.Equal("it", parent.Path.Path);
    }

    [Fact]
    public void Update_IdentifierWithSeparator_LeavesDepartmentUnchanged()
    {
        var department = TestData.Department(identifier: "it");
        var name = department.Name;

        Assert.Throws<ArgumentException>(() =>
            department.Update(TestData.Text("New name"), TestData.Text("it.support")));

        Assert.Equal(name, department.Name);
        Assert.Equal("it", department.Identifier.Value);
        Assert.Equal("it", department.Path.Path);
    }

    [Fact]
    public void Update_AllValues_ChangesNameAndIdentifier()
    {
        var department = TestData.Department();

        department.Update(TestData.Text("Инженерный отдел"), TestData.Text("engineering"));

        Assert.Equal("Инженерный отдел", department.Name.Value);
        Assert.Equal("engineering", department.Identifier.Value);
    }

    [Fact]
    public void Update_NoArguments_DoesNotChangeStateOrDate()
    {
        var department = TestData.Department();
        var name = department.Name;
        var identifier = department.Identifier;
        var path = department.Path;
        var updatedAt = department.LifeTime.UpdatedAt;

        department.Update();

        Assert.Equal(name, department.Name);
        Assert.Equal(identifier, department.Identifier);
        Assert.Equal(path, department.Path);
        Assert.Equal(updatedAt, department.LifeTime.UpdatedAt);
    }

    [Fact]
    public void Update_ArchivedDepartment_ThrowsWithoutChangingValues()
    {
        var department = TestData.Department();
        var name = department.Name;
        var identifier = department.Identifier;
        department.Archive();
        var updatedAt = department.LifeTime.UpdatedAt;

        Assert.Throws<InvalidOperationException>(() =>
            department.Update(TestData.Text("Новое"), TestData.Text("new")));

        Assert.Equal(name, department.Name);
        Assert.Equal(identifier, department.Identifier);
        Assert.Equal(updatedAt, department.LifeTime.UpdatedAt);
    }

    [Fact]
    public void Archive_ActiveDepartment_SoftDeletesDepartment()
    {
        var department = TestData.Department();
        var id = department.Id;
        var createdAt = department.LifeTime.CreatedAt;

        department.Archive();

        Assert.True(department.LifeTime.IsDeleted);
        Assert.NotNull(department.LifeTime.DeletedAt);
        Assert.Equal(department.LifeTime.DeletedAt, department.LifeTime.UpdatedAt);
        Assert.Equal(id, department.Id);
        Assert.Equal(createdAt, department.LifeTime.CreatedAt);
    }

    [Fact]
    public void Archive_AlreadyArchived_DoesNotChangeDates()
    {
        var department = TestData.Department();
        department.Archive();
        var deletedAt = department.LifeTime.DeletedAt;

        department.Archive();

        Assert.Equal(deletedAt, department.LifeTime.DeletedAt);
        Assert.Equal(deletedAt, department.LifeTime.UpdatedAt);
    }

    [Fact]
    public void RestoreLifetime_ArchivedDepartment_AllowsUpdatingAgain()
    {
        var department = TestData.Department();
        department.Archive();

        department.LifeTime.Restore();
        department.Update(name: TestData.Text("Новый отдел"));

        Assert.False(department.LifeTime.IsDeleted);
        Assert.Equal("Новый отдел", department.Name.Value);
    }
}
