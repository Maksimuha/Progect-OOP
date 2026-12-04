using Core.Shared;

namespace Core.Tests;

internal static class TestData
{
    public static DOnotEmptyString Text(string value) => DOnotEmptyString.Create(value, 200);

    public static Department Department(string name = "Разработка", string identifier = "development")
        => Core.Department.CreateRoot(Text(name), Text(identifier));

    public static Location Location(string name = "Офис", string address = "ул. Ленина, 1")
        => Core.Location.Create(Text(name), Text(address), TimeZonee.Create(Text("Asia/Novosibirsk")));

    public static Position Position(string name = "Программист")
        => Core.Position.Create(Text(name), Text("Разработка программного обеспечения"));
}