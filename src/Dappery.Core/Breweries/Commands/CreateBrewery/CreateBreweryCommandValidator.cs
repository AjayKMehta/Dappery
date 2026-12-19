using System.Diagnostics.CodeAnalysis;

using Dappery.Core.Extensions;

using FluentValidation;

namespace Dappery.Core.Breweries.Commands.CreateBrewery;

[ExcludeFromCodeCoverage]
public class CreateBreweryCommandValidator : AbstractValidator<CreateBreweryCommand>
{
    public CreateBreweryCommandValidator()
    {
        _ = RuleFor(static b => b.Dto)
            .NotNull()
            .WithMessage("A request must contain valid creation data");

        RuleFor(static b => b.Dto!.Name)
            .NotNullOrEmpty();

        _ = RuleFor(static b => b.Dto.Address)
            .NotNull()
            .WithMessage("Must supply the address of the brewery when creating");

        RuleFor(static b => b.Dto.Address!.City)
            .NotNullOrEmpty();

        RuleFor(static b => b.Dto.Address!.State)
            .HasValidStateAbbreviation();

        RuleFor(static b => b.Dto.Address!.StreetAddress)
            .HasValidStreetAddress();

        RuleFor(static b => b.Dto.Address!.ZipCode)
            .HasValidZipCode();
    }
}
