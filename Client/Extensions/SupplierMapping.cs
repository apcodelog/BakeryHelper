using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class SupplierMapping
{
    public static SupplierListDto MapToList(this Supplier s)
    {
        return new SupplierListDto()
        {
            Id = s.Id,
            CompanyName = s.Name,
            Email = s.ContactInfo.Email
        };
    }

    public static SupplierCardDto MapToCard(this Supplier s)
    {
        return new SupplierCardDto()
        {
            Id = s.Id,
            CompanyName = s.Name,
            AddressLine = s.Address.AddressLine,
            PostalCode = s.Address.PostalCode.Code,
            City = s.Address.PostalCode.City.Name,
            Country = s.Address.PostalCode.City.Country.Name,
            FirstName = s.ContactInfo.FirstName,
            LastName = s.ContactInfo.LastName,
            Email = s.ContactInfo.Email,
            Phone = s.ContactInfo.Phone
        };
    }

    public static SupplierFilterDto MapToFilter(this Supplier s)
    {
        return new SupplierFilterDto()
        {
            Id = s.Id,
            Name = s.Name,
            FilterType = Enums.SupplierFilterTypeEnum.SpecificSupplier
        };
    }
}
