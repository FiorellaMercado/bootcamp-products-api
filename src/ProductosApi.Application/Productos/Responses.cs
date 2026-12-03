namespace ProductosApi.Application.Productos;
using ProductosApi.Domain.Productos;

public record ProductoResponse(int Id, string Nombre, int Stock);
internal static class ProductoMappings
{
    public static ProductoResponse ToResponse(this Producto p) => new(p.Id, p.Nombre, p.Stock);
}