using FluentValidation;
using Microsoft.Extensions.Options;

namespace ProductosApi.Application.Productos.Commands.ActualizarProducto;

internal sealed class ActualizarProductoCommandValidator : AbstractValidator<ActualizarProductoCommand>
{
    public ActualizarProductoCommandValidator(IOptions<ProductSettings> settings)
    {
        var stockMinimo = settings.Value.MinimumStock;
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El id debe ser mayor que 0");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del producto es obligatorio")
            .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres");

        RuleFor(x => x.Stock)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo")
            .GreaterThanOrEqualTo(stockMinimo)
                .WithMessage($"El stock no puede ser menor al mínimo ({stockMinimo})");
    }
}