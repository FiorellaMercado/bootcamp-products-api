using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductosApi.Infrastructure.Persistence;
using ProductosApi.Application.Abstractions.Data;
using ProductosApi.Infrastructure.ReadModels;
using ProductosApi.Domain.Productos;


namespace ProductosApi.Infrastructure;


public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("BootcampDb")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'ConnectionStrings:BootcampDb'.");
        
        services.AddDbContext<ProductosDbContext>(options => options.UseNpgsql(connectionString));
        //Escritura
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ProductosDbContext>());
        services.AddScoped<IProductoRepository, ProductoRepository>();
                
        //Lectura
        services.AddScoped<IProductosReadStore, ProductosReadStore>();
        return services;
    }
    public static void InicializarBaseDeDatos(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductosDbContext>();
        db.Database.EnsureCreated();
        DatosIniciales.Cargar(db);
    }
}