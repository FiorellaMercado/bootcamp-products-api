using System.Diagnostics;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ProductosApi.Application.Abstractions.Messaging;
using ProductosApi.Application.Common;

namespace ProductosApi.Application.Behaviors;

/// <summary> deja un registro de cada mensaje y cuanto dura</summary>
internal sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var nombre = typeof(TRequest).Name;
        var inicio = Stopwatch.GetTimestamp();
        try
        {
            var response = await next();
            logger.LogInformation("{Request} completado en {Ms:N1} ms", nombre, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
            return response;
        }
        catch (ValidationException ex)
        {
            logger.LogWarning("{Request} rechazado por validación en {Ms:N1} ms: {Errores}",
                nombre, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds,
                ex.Errors.Select(e => e.ErrorMessage).ToArray());
            throw;
        }
        catch (NotFoundException ex)
        {
            logger.LogWarning("{Request} no encontró el recurso en {Ms:N1} ms: {Detalle}",
                nombre, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds, ex.Message);
            throw;
        }
    }
}