using FluentValidation;

namespace ProductosApi.Application.Productos.Commands.AgregarProducto;

internal sealed class AgregarProductoCommandValidator : AbstractValidator<AgregarProductoCommand>
{
    public AgregarProductoCommandValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del producto es obligatorio")
            .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres");
    }
}