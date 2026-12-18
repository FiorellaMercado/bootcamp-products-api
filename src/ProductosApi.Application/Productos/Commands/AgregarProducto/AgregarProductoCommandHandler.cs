using Microsoft.Extensions.Logging;
using ProductosApi.Application.Abstractions;
using ProductosApi.Application.Abstractions.Messaging;
using ProductosApi.Domain.Productos;

namespace ProductosApi.Application.Productos.Commands.AgregarProducto;

internal sealed class AgregarProductoCommandHandler(
    IProductoRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<AgregarProductoCommandHandler> logger) : ICommandHandler<AgregarProductoCommand, ProductoResponse>
{
    public async Task<ProductoResponse> Handle(AgregarProductoCommand command, CancellationToken ct)
    {
        var producto = new Producto { Nombre = command.Nombre, Stock = command.Stock };
        repository.Agregar(producto);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Producto creado {ProductoId} {Nombre} con stock {Stock}", producto.Id, producto.Nombre, producto.Stock);
        return producto.ToResponse();
    }
}