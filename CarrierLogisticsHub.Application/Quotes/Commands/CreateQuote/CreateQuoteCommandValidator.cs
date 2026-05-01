using FluentValidation;

namespace CarrierLogisticsHub.Application.Quotes.Commands.CreateQuote;

/// <summary>
/// Validator for CreateQuoteCommand
/// </summary>
public class CreateQuoteCommandValidator : AbstractValidator<CreateQuoteCommand>
{
    public CreateQuoteCommandValidator()
    {
        RuleFor(x => x.OriginZipCode)
            .NotEmpty().WithMessage("Origin ZIP code is required")
            .Length(5).WithMessage("Origin ZIP code must be 5 digits")
            .Matches(@"^\d{5}$").WithMessage("Origin ZIP code must be numeric");

        RuleFor(x => x.DestinationZipCode)
            .NotEmpty().WithMessage("Destination ZIP code is required")
            .Length(5).WithMessage("Destination ZIP code must be 5 digits")
            .Matches(@"^\d{5}$").WithMessage("Destination ZIP code must be numeric");

        RuleFor(x => x.Weight)
            .GreaterThan(0).WithMessage("Weight must be greater than zero");

        RuleFor(x => x.CarrierId)
            .NotEmpty().WithMessage("Carrier ID is required");
    }
}
