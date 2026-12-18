using Microsoft.Extensions.Logging;
using ProductosApi.Application.Abstractions.Messaging;
using ProductosApi.Application.Common;
using ProductosApi.Domain.Productos;

namespace ProductosApi.Application.Productos.Commands.ActualizarParcialProducto;

internal sealed class ActualizarParcialProductoCommandHandler(
    IProductoRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<ActualizarParcialProductoCommandHandler> logger
) : ICommandHandler<ActualizarParcialProductoCommand, ProductoResponse>
{
    public async Task<ProductoResponse> Handle(ActualizarParcialProductoCommand command, CancellationToken ct)
    {
        var producto = await repository.ObtenerPorIdAsync(command.Id, ct)
            ?? throw NotFoundException.Producto(command.Id);

        // Solo se modifica lo que s[i vino en el body
        if (command.Nombre is not null)
            producto.Nombre = command.Nombre;

        if (command.Stock is not null)
            producto.Stock = command.Stock.Value;

        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Producto actualizado parcialmente {ProductoId}", producto.Id);

        return producto.ToResponse();
    }
}