using FluentValidation;
using Microsoft.Extensions.Options;

namespace ProductosApi.Application.Productos.Commands.ActualizarParcialProducto;

internal sealed class ActualizarParcialProductoCommandValidator : AbstractValidator<ActualizarParcialProductoCommand>
{
    public ActualizarParcialProductoCommandValidator(IOptions<ProductSettings> settings)
    {
        var stockMinimo = settings.Value.MinimumStock;
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El id debe ser mayor que 0");

        // Un PATCH vacio. al menos un campo.
        RuleFor(x => x)
            .Must(x => x.Nombre is not null || x.Stock is not null)
            .OverridePropertyName("body")
            .WithMessage("Debe enviar al menos un campo a modificar (nombre o stock)");

        // si hay campo, entonces
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del producto no puede estar vacio")
            .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres")
            .When(x => x.Nombre is not null);

        RuleFor(x => x.Stock)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo")
            .GreaterThanOrEqualTo(stockMinimo)
                .WithMessage($"El stock no puede ser menor al mínimo ({stockMinimo})")
            .When(x => x.Stock is not null);
    }
}