using ProductosApi.Application.Abstractions.Messaging;
using ProductosApi.Application.Common;
using ProductosApi.Domain.Productos;
using Microsoft.Extensions.Logging;

namespace ProductosApi.Application.Productos.Commands.ActualizarProducto;

internal sealed class ActualizarProductoCommandHandler(
    IProductoRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<ActualizarProductoCommandHandler> logger
) : ICommandHandler<ActualizarProductoCommand, ProductoResponse>
{
    public async Task<ProductoResponse> Handle(ActualizarProductoCommand command, CancellationToken ct)
    {
        var producto = await repository.ObtenerPorIdAsync(command.Id, ct)
        ?? throw NotFoundException.Producto(command.Id);

        producto.Nombre= command.Nombre;
        producto.Stock = command.Stock;
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Producto actualizado {ProductoId} {Nombre} con stock {Stock}",
            producto.Id, producto.Nombre, producto.Stock);
        return producto.ToResponse();
    }
}