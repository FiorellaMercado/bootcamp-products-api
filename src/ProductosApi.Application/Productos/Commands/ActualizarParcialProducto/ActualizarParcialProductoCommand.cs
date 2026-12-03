using ProductosApi.Application.Abstractions.Messaging;

namespace ProductosApi.Application.Productos.Commands.ActualizarParcialProducto;
public sealed record ActualizarParcialProductoCommand(int Id, string? Nombre, int? Stock) : ICommand<ProductoResponse>;