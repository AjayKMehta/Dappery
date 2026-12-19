using System.Diagnostics.CodeAnalysis;

using Dappery.Core.Extensions;

using FluentValidation;

namespace Dappery.Core.Beers.Commands.CreateBeer;

[ExcludeFromCodeCoverage]
public class CreateBeerCommandValidator : AbstractValidator<CreateBeerCommand>
{
    public CreateBeerCommandValidator()
    {
        _ = RuleFor(static b => b.Dto)
            .NotNull()
            .WithMessage("Must supply a request object to create a beer");

        RuleFor(static b => b.Dto.Name)
            .NotNullOrEmpty();

        RuleFor(static b => b.Dto.Style)
            .NotNullOrEmpty();

        _ = RuleFor(static b => b.Dto.BreweryId)
            .NotEmpty()
            .WithMessage("Must supply the brewery ID");
    }
}
