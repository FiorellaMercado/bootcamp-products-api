namespace ProductosApi.Application.Abstractions.Messaging;

/// <summary> sin valor: para Commands que no devuelven nada.</summary>
public readonly struct Unit
{
    public static readonly Unit Value = new();
}