using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Dappery.Core.Data;
using Dappery.Domain.Entities;

using Shouldly;

namespace Dappery.Data.Tests;

internal sealed class BreweryRepositoryTest : TestFixture
{
    [Test]
    public async Task GetAllBreweriesWhenInvokedAndBreweriesExistReturnsValidListOfBreweriesAsync()
    {
        // Arrange
        using IUnitOfWork unitOfWork = UnitOfWork;

        // Act
        var breweries = (await unitOfWork.BreweryRepository.GetAllBreweries(CancellationTestToken)).ToList();
        unitOfWork.Commit();

        // Assert
        _ = breweries.ShouldNotBeNull();
        breweries.ShouldNotBeEmpty();
        breweries.Count.ShouldBe(2);
        breweries.All(static br => br.Address is not null).ShouldBeTrue();
        breweries.All(static br => br.Beers is not null).ShouldBeTrue();
        breweries.All(static br => br.Beers.Count > 0).ShouldBeTrue();

        Brewery? brewery = breweries.Find(static br => br.Name == "Fall River Brewery");
        brewery?.Beers.ShouldContain(static b => b.Name == "Hexagenia");
        brewery?.Beers.ShouldContain(static b => b.Name == "Widowmaker");
        brewery?.Beers.ShouldContain(static b => b.Name == "Hooked");

        brewery = breweries.Find(static br => br.Name == "Sierra Nevada Brewing Company");
        brewery?.Beers.ShouldContain(static b => b.Name == "Pale Ale");
        brewery?.Beers.ShouldContain(static b => b.Name == "Hazy Little Thing");
    }

    [Test]
    public async Task GetAllBreweriesWhenInvokedAndNoBreweriesExistReturnsEmptyListAsync()
    {
        // Arrange
        using IUnitOfWork unitOfWork = UnitOfWork;
        await unitOfWork.BreweryRepository.DeleteBrewery(1, CancellationTestToken);
        await unitOfWork.BreweryRepository.DeleteBrewery(2, CancellationTestToken);

        // Act
        var breweries = (await unitOfWork.BreweryRepository.GetAllBreweries(CancellationTestToken)).ToList();
        unitOfWork.Commit();

        // Assert
        breweries.ShouldNotBeNull().ShouldBeOfType<List<Brewery>>().ShouldBeEmpty();
    }

    [Test]
    public async Task GetBreweryByIdWhenInvokedAndBreweryExistReturnsValidBreweryWithBeersAndAddressAsync()
    {
        // Arrange
        using IUnitOfWork unitOfWork = UnitOfWork;

        // Act
        Brewery? brewery = await unitOfWork.BreweryRepository.GetBreweryById(1, CancellationTestToken);
        unitOfWork.Commit();

        // Assert
        _ = brewery.ShouldNotBeNull().ShouldBeOfType<Brewery>();
        _ = brewery.Address.ShouldNotBeNull();
        brewery.BeerCount.ShouldBe(3);

        ICollection<Beer> beers = brewery.Beers.ShouldNotBeNull();
        beers.ShouldNotBeEmpty();
        beers.ShouldContain(static b => b.Name == "Hexagenia");
        beers.ShouldContain(static b => b.Name == "Widowmaker");
        beers.ShouldContain(static b => b.Name == "Hooked");
    }

    [Test]
    public async Task GetBreweryByIdWhenInvokedAndNoBreweryExistReturnsNullAsync()
    {
        // Arrange
        using IUnitOfWork unitOfWork = UnitOfWork;

        // Act
        Brewery? brewery = await unitOfWork.BreweryRepository.GetBreweryById(11, CancellationTestToken);
        unitOfWork.Commit();

        // Assert
        brewery.ShouldBeNull();
    }

    [Test]
    public async Task CreateBreweryWhenBreweryIsValidReturnsNewlyInsertedBreweryAsync()
    {
        // Arrange
        using IUnitOfWork unitOfWork = UnitOfWork;
        var breweryToInsert = new Brewery
        {
            Name = "Bike Dog Brewing Company",
            Address = new Address
            {
                StreetAddress = "123 Sacramento St.",
                City = "Sacramento",
                State = "CA",
                ZipCode = "95811",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Act
        var breweryId = await unitOfWork.BreweryRepository.CreateBrewery(breweryToInsert, CancellationTestToken);
        Brewery? insertedBrewery = await unitOfWork.BreweryRepository.GetBreweryById(breweryId, CancellationTestToken);
        unitOfWork.Commit();

        // Assert
        Brewery brewery = insertedBrewery
            .ShouldNotBeNull()
            .ShouldBeOfType<Brewery>();
        brewery.Beers.ShouldBeEmpty();

        Address address = insertedBrewery.Address.ShouldNotBeNull();
        address.StreetAddress.ShouldBe(breweryToInsert.Address.StreetAddress);
        address.BreweryId.ShouldBe(3);
    }

    [Test]
    public async Task UpdateBreweryWhenBreweryIsValidAndAddressIsNotUpdatedReturnsUpdatedBreweryAsync()
    {
        // Arrange
        using IUnitOfWork unitOfWork = UnitOfWork;
        var breweryToUpdate = new Brewery
        {
            Id = 2,
            Name = "Sierra Nevada Brewing Company Of Brewing",
            Address = new Address
            {
                StreetAddress = "1075 E 20th St",
                City = "Chico",
                State = "CA",
                ZipCode = "95928",
                UpdatedAt = DateTime.UtcNow,
                BreweryId = 2
            },
            UpdatedAt = DateTime.UtcNow
        };

        // Act
        await unitOfWork.BreweryRepository.UpdateBrewery(breweryToUpdate, CancellationTestToken);
        Brewery? updatedBrewery = await unitOfWork.BreweryRepository.GetBreweryById(breweryToUpdate.Id, CancellationTestToken);
        unitOfWork.Commit();

        // Assert
        Brewery brewery = updatedBrewery
            .ShouldNotBeNull()
            .ShouldBeOfType<Brewery>();
        brewery.Beers.ShouldNotBeNull().ShouldNotBeEmpty();

        Address address = brewery.Address.ShouldNotBeNull();
        address.StreetAddress.ShouldBe(breweryToUpdate.Address.StreetAddress);
        address.BreweryId.ShouldBe(2);
    }

    [Test]
    public async Task UpdateBreweryWhenBreweryIsValidAndAddressIsUpdatedReturnsUpdatedBreweryAsync()
    {
        // Arrange
        using IUnitOfWork unitOfWork = UnitOfWork;
        var breweryToUpdate = new Brewery
        {
            Id = 2,
            Name = "Sierra Nevada Brewing Company Of Brewing",
            Address = new Address
            {
                Id = 2,
                StreetAddress = "123 Happy St.",
                City = "Redding",
                State = "CA",
                ZipCode = "96002",
                UpdatedAt = DateTime.UtcNow,
                BreweryId = 2
            },
            UpdatedAt = DateTime.UtcNow
        };

        // Act
        await unitOfWork.BreweryRepository.UpdateBrewery(breweryToUpdate, CancellationTestToken, true);
        Brewery? updatedBrewery = await unitOfWork.BreweryRepository.GetBreweryById(breweryToUpdate.Id, CancellationTestToken);
        unitOfWork.Commit();

        // Assert
        Brewery brewery = updatedBrewery.ShouldNotBeNull().ShouldBeOfType<Brewery>();
        brewery.Beers.ShouldNotBeNull().ShouldNotBeEmpty();

        Address address = updatedBrewery.Address.ShouldNotBeNull();
        address.StreetAddress.ShouldBe(breweryToUpdate.Address.StreetAddress);
        address.ZipCode.ShouldBe(breweryToUpdate.Address.ZipCode);
        address.City.ShouldBe(breweryToUpdate.Address.City);
        address.BreweryId.ShouldBe(2);
    }

    [Test]
    public async Task DeleteBreweryWhenBreweryExistsRemovesBreweryAndAllAssociatedBeersAndAddressAsync()
    {
        // Arrange
        using IUnitOfWork unitOfWork = UnitOfWork;
        (await unitOfWork.BreweryRepository.GetAllBreweries(CancellationTestToken))?.Count().ShouldBe(2);
        (await unitOfWork.BeerRepository.GetAllBeersAsync(CancellationToken.None))?.Count().ShouldBe(5);

        // Act
        await unitOfWork.BreweryRepository.DeleteBrewery(1, CancellationTestToken);
        var breweries = (await unitOfWork.BreweryRepository.GetAllBreweries(CancellationTestToken)).ToList();
        (await unitOfWork.BeerRepository.GetAllBeersAsync(CancellationToken.None))?.Count().ShouldBe(2);
        unitOfWork.Commit();

        // Assert
        _ = breweries.ShouldNotBeNull();
        breweries.Count.ShouldBe(1);
        breweries.ShouldNotContain(static br => br.Name == "Fall River Brewery");
    }
}
