namespace infostructure;

public class BDConfig
{
    public string ConnectionString { get; set; } = string.Empty;

    public string ToConnectionString()
    {
        if (string.IsNullOrWhiteSpace(ConnectionString))
        {
            throw new InvalidOperationException("BDConfig: строка подключения не задана.");
        }
        return ConnectionString;
    }
}
