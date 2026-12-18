using Microsoft.Extensions.Logging;
using ProductosApi.Application.Abstractions.Messaging;
using ProductosApi.Application.Common;
using ProductosApi.Domain.Productos;

namespace ProductosApi.Application.Productos.Commands.EliminarProducto;

internal sealed class EliminarProductoCommandHandler(
    IProductoRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<EliminarProductoCommandHandler> logger) : ICommandHandler<EliminarProductoCommand, Unit>
{
    public async Task<Unit> Handle(EliminarProductoCommand command, CancellationToken ct)
    {
        var producto = await repository.ObtenerPorIdAsync(command.Id, ct) ?? 
            throw NotFoundException.Producto(command.Id);

        repository.Eliminar(producto);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Producto eliminado {ProductoId}", command.Id);

        return Unit.Value;
    }
}