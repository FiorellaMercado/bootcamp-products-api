using ProductosApi.Domain.Productos;

namespace ProductosApi.Infrastructure.Persistence;

internal static class DatosIniciales
{
    internal static void Cargar(ProductosDbContext db)
    {
        if (db.Productos.Any()) return;

        db.Productos.AddRange(
            new Producto {Nombre = "Teclado", Stock = 10},
            new Producto {Nombre = "Mouse", Stock = 20}
        );
        db.SaveChanges();  
    }
}