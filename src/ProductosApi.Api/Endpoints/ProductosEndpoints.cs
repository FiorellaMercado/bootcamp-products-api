namespace ProductosApi.Endpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using ProductosApi.Models;
using ProductosApi.Domain.Productos;
using ProductosApi.Application.Abstractions;
using ProductosApi.Application.Abstractions.Messaging;
using ProductosApi.Application.Productos.Queries;
using ProductosApi.Application.Productos.Commands.AgregarProducto;
using ProductosApi.Application.Productos;
using ProductosApi.Application.Productos.Commands.ActualizarProducto;
using ProductosApi.Application.Productos.Commands.EliminarProducto;
using ProductosApi.Application.Productos.Commands.ActualizarParcialProducto;

public static class ProductosEndpoints
{
    public static IEndpointRouteBuilder MapProductosEndpoints(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/v1/productos")
            .WithTags("Productos")
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        grupo.MapGet("/", async (ISender sender, CancellationToken ct) =>
        {
            return TypedResults.Ok(await sender.Send(new ListarProductosQuery(), ct));
        }).WithName("ListarProductos")
        .WithSummary("Lista los productos")
        .WithDescription("Devuelve todos los productos registrados.");

        grupo.MapGet("/{id}", async (int id, ISender sender, CancellationToken ct) =>
        {
            return TypedResults.Ok(await sender.Send(new ObtenerProductoQuery(id), ct));
        }).WithName("ObtenerProducto")
        .WithSummary("Obtiene un producto")
        .WithDescription("Devuelve el producto con el id indicado, o 404 si no existe.")
        .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapPost("/", async (AgregarProductoCommand command, ISender sender, CancellationToken ct) =>
        {
            var producto = await sender.Send(command, ct);
            return TypedResults.CreatedAtRoute(producto, "ObtenerProducto", new { id = producto.Id });
        }).WithName("AgregarProducto")
        .WithSummary("Crea un producto")
        .WithDescription("Crea un producto. El stock no puede ser negativo ni menor al mínimo configurado.")
        .ProducesValidationProblem();

        grupo.MapPut("/{id}", async (int id, ProductoBody body, ISender sender, CancellationToken ct) =>
        {
            return TypedResults.Ok(await sender.Send(new ActualizarProductoCommand(id, body.Nombre, body.Stock), ct));
        }).WithName("ActualizarProducto")
        .WithSummary("Reemplaza un producto")
        .WithDescription("Reemplaza el nombre y el stock del producto indicado.")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapPatch("/{id}", async (int id, ProductoParcialBody body, ISender sender, CancellationToken ct) =>
        {
            return TypedResults.Ok(await sender.Send(new ActualizarParcialProductoCommand(id, body.Nombre, body.Stock), ct));
        }).WithName("ActualizarParcialProducto")
        .WithSummary("Actualiza un producto parcialmente")
        .WithDescription("Modifica solo los campos enviados en el cuerpo de la solicitud.")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapDelete("/{id}", async (int id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new EliminarProductoCommand(id), ct);
            return TypedResults.NoContent();
        }).WithName("EliminarProducto")
        .WithSummary("Elimina un producto")
        .WithDescription("Elimina el producto indicado, o devuelve 404 si no existe.")
        .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}