using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Dappery.Core.Data;
using Dappery.Core.Extensions;
using Dappery.Domain.Dtos.Beer;
using Dappery.Domain.Entities;
using Dappery.Domain.Media;

using MediatR;

namespace Dappery.Core.Beers.Queries.GetBeers;

public class GetBeersQueryHandler : IRequestHandler<GetBeersQuery, BeerResourceList>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetBeersQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<BeerResourceList> Handle(GetBeersQuery request, CancellationToken cancellationToken)
    {
        // Retrieve all of our beers from the database
        IEnumerable<Beer>? beers = await _unitOfWork.BeerRepository.GetAllBeersAsync(cancellationToken).ConfigureAwait(false);

        // Clean up our resources
        _unitOfWork.Commit();

        // Map our beers and return the response
        IEnumerable<BeerDto>? mappedBeers = beers.Select(static b => b.ToBeerDto());

        // Return our mapped beers
        return new BeerResourceList(mappedBeers);
    }
}
