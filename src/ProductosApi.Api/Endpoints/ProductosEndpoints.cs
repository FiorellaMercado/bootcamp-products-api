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
        var grupo = app.MapGroup("/productos").WithTags("Productos");

        grupo.MapGet("/", async (ISender sender, CancellationToken ct) =>
        {
            return TypedResults.Ok(await sender.Send(new ListarProductosQuery(),ct));
        }).WithName("ListarProductos");

        grupo.MapGet("/{id}", async (int id, ISender sender, CancellationToken ct) =>
        {
            return TypedResults.Ok(await sender.Send(new ObtenerProductoQuery(id), ct));
        }).WithName("ObtenerProducto")
        .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapPost("/", async (AgregarProductoCommand command, ISender sender, CancellationToken ct) =>
        {
            var producto = await sender.Send(command, ct);
            return TypedResults.CreatedAtRoute(producto,"ObtenerProducto", new {id= producto.Id});
        });

        grupo.MapPut("/{id}", async (int id, ProductoBody body, ISender sender, CancellationToken ct) =>
        {
            return TypedResults.Ok(await sender.Send(new ActualizarProductoCommand(id, body.Nombre, body.Stock), ct));
        }).ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapPatch("/{id}", async (int id, ProductoParcialBody body, ISender sender, CancellationToken ct) =>{
            return TypedResults.Ok(await sender.Send(new ActualizarParcialProductoCommand(id, body.Nombre, body.Stock), ct));
        }).ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapDelete("/{id}", async (int id, ISender sender, CancellationToken ct)=>{
            
            await sender.Send(new EliminarProductoCommand(id),ct);
            return TypedResults.NoContent();
        }).ProducesProblem(StatusCodes.Status404NotFound);

        return app;

    }
}