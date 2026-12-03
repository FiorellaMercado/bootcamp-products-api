namespace ProductosApi.Models;
record ProductoBody(string Nombre, int Stock);

record ProductoParcialBody(string? Nombre, int? Stock);