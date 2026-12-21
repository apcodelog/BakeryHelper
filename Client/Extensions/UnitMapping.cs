using System;
using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class UnitMapping
{
    public static UnitDropdownListDto MapToDropdownList(this Unit u)
    {
        return new UnitDropdownListDto()
        {
            Id = u.Id,
            Name = u.Name
        };
    }
}
