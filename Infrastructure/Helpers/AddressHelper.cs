using System;
using Core.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Specifications;

namespace Infrastructure.Helpers;

public class AddressHelper(IGenericRepository<PostalCode> postalCodeRepo, IGenericRepository<City> cityRepo, IGenericRepository<Country> countryRepo)
{
    public async Task<Address> GetAddress(string addressLine, string code, string cityName, string countryName)
    {
        var country = (await countryRepo.ListAsync(new CountrySpecification()))
            .FirstOrDefault(c => c.Name == countryName)
            ?? new Country { Name = countryName };

        var city = (await cityRepo.ListAsync(new CitySpecification()))
            .FirstOrDefault(c => c.Name == cityName && c.Country.Name == countryName)
            ?? new City { Name = cityName, Country = country };

        var postalCode = (await postalCodeRepo.ListAsync(new PostalCodeSpecification()))
            .FirstOrDefault(p => p.Code == code && p.City.Name == cityName && p.City.Country.Name == countryName)
            ?? new PostalCode { Code = code, City = city };

        return new Address
        {
            AddressLine = addressLine,
            PostalCode = postalCode
        };
    }
}
