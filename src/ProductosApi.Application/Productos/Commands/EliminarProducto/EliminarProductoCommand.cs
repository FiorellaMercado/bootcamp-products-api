using ProductosApi.Application.Abstractions.Messaging;

namespace ProductosApi.Application.Productos.Commands.EliminarProducto;

public sealed record EliminarProductoCommand(int Id) : ICommand<Unit>;
