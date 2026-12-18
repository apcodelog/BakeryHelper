using System;
using Client.Enums;

namespace Client.DTOs;

public class SupplierFilterDto
{
    public int? Id { get; set; }
    public required string Name { get; set; }
    public SupplierFilterTypeEnum FilterType { get; set; }
}
