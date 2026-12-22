namespace Core.Shared;

public record TreePath
{
    private const char Separator = '.';

    public string Path { get; }
    public short Depth { get; }

    private TreePath(string path, short depth)
    {
        Path = path;
        Depth = depth;
    }

    // Единая точка создания из строки (для восстановления из БД)
    public static TreePath Create(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Путь не может быть пустым.");

        var parts = path.Split(Separator);

        if (parts.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException(
                "Путь не может содержать пустые сегменты.");
        }

        return new TreePath(path, (short)parts.Length);
    }

    // Создание корневого пути
    public static TreePath CreateRoot(DOnotEmptyString departmentId)
    {
        ValidateSegment(departmentId);
        return new TreePath(departmentId.Value, 1);
    }

    // Формирование дочернего пути
    public TreePath AppendedChild(DOnotEmptyString childId)
    {
        ValidateSegment(childId);
        return new TreePath($"{Path}{Separator}{childId.Value}", (short)(Depth + 1));
    }

    public TreePath WithLastSegment(DOnotEmptyString identifier)
    {
        ValidateSegment(identifier);
        var prefix = Path[..(Path.LastIndexOf(Separator) + 1)];
        return new TreePath(prefix + identifier.Value, Depth);
    }

    private static void ValidateSegment(DOnotEmptyString identifier)
    {
        ArgumentNullException.ThrowIfNull(identifier);
        if (identifier.Value.Contains(Separator))
            throw new ArgumentException("Идентификатор подразделения не может содержать точку.", nameof(identifier));
    }

    // Проверка, что текущий путь — потомок другого
    public bool IsDescendantOf(TreePath other)
    {
        if (other is null) return false;
        return Path.StartsWith(other.Path + Separator, StringComparison.Ordinal);
    }
}
