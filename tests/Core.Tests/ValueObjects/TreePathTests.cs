using Core.Shared;

namespace Core.Tests.ValueObjects;

public sealed class TreePathTests
{
    [Theory]
    [InlineData("development")]
    [InlineData("sales")]
    [InlineData("отдел")]
    public void CreateRoot_Identifier_CreatesDepthOne(string identifier)
    {
        var path = TreePath.CreateRoot(TestData.Text(identifier));

        Assert.Equal(identifier, path.Path);
        Assert.Equal(1, path.Depth);
    }

    [Fact]
    public void AppendedChild_ValidIdentifier_AppendsSegmentAndIncrementsDepth()
    {
        var root = TreePath.CreateRoot(TestData.Text("company"));
        var child = root.AppendedChild(TestData.Text("development"));

        Assert.Equal("company.development", child.Path);
        Assert.Equal(2, child.Depth);
        Assert.Equal("company", root.Path);
        Assert.Equal(1, root.Depth);
    }

    [Theory]
    [InlineData("company")]
    [InlineData("company.development")]
    [InlineData("company.development.backend")]
    public void Create_PathProducedFromIdentifiers_RestoresPathAndDepth(string text)
    {
        // CreateRoot и AppendedChild используют строковые идентификаторы подразделений.
        var original = BuildPath(text);
        var path = TreePath.Create(original.Path);

        Assert.Equal(original.Path, path.Path);
        Assert.Equal(text.Split('.').Length, path.Depth);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(".company")]
    [InlineData("company.")]
    [InlineData("company..development")]
    [InlineData("company. .development")]
    public void Create_EmptyPathOrSegment_ThrowsArgumentException(string? text)
    {
        Assert.Throws<ArgumentException>(() => TreePath.Create(text!));
    }

    [Theory]
    [InlineData("company", "company.child", true)]
    [InlineData("company", "company.child.grandchild", true)]
    [InlineData("company", "company", false)]
    [InlineData("company", "company2.child", false)]
    [InlineData("company.child", "company", false)]
    [InlineData("company.left", "company.right", false)]
    public void IsDescendantOf_ComparedPaths_UsesSegmentBoundaries(
        string ancestor, string candidate, bool expected)
    {
        var ancestorPath = BuildPath(ancestor);
        var candidatePath = BuildPath(candidate);

        Assert.Equal(expected, candidatePath.IsDescendantOf(ancestorPath));
    }

    [Fact]
    public void IsDescendantOf_Null_ReturnsFalse()
    {
        Assert.False(TreePath.CreateRoot(TestData.Text("company")).IsDescendantOf(null!));
    }

    [Fact]
    public void Equality_SamePathAndDepth_AreEqual()
    {
        var left = TreePath.CreateRoot(TestData.Text("company")).AppendedChild(TestData.Text("child"));
        var right = TreePath.CreateRoot(TestData.Text("company")).AppendedChild(TestData.Text("child"));

        Assert.Equal(left, right);
    }

    [Fact]
    public void Create_GuidSegments_RestoresExistingGuidPath()
    {
        var text = "11111111-1111-1111-1111-111111111111.22222222-2222-2222-2222-222222222222";

        var original = BuildPath(text);
        var path = TreePath.Create(original.Path);

        Assert.Equal(original.Path, path.Path);
        Assert.Equal(2, path.Depth);
    }

    private static TreePath BuildPath(string text)
    {
        var identifiers = text.Split('.');
        var path = TreePath.CreateRoot(TestData.Text(identifiers[0]));

        foreach (var identifier in identifiers.Skip(1))
            path = path.AppendedChild(TestData.Text(identifier));

        return path;
    }
}