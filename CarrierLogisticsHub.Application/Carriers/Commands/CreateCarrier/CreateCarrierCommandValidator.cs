using FluentValidation;

namespace CarrierLogisticsHub.Application.Carriers.Commands.CreateCarrier;

/// <summary>
/// Validator for CreateCarrierCommand
/// </summary>
public class CreateCarrierCommandValidator : AbstractValidator<CreateCarrierCommand>
{
    public CreateCarrierCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Carrier name is required")
            .MaximumLength(200).WithMessage("Carrier name cannot exceed 200 characters");

        RuleFor(x => x.BaseRate)
            .GreaterThan(0).WithMessage("Base rate must be greater than zero");
    }
}
