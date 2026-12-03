namespace ProductosApi.Application.Productos;

public sealed class ProductSettings
{
    public const string SectionName = "ProductSettings";

    public int MinimumStock { get; init; }
}