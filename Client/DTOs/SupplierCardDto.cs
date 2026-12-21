using System;

namespace Client.DTOs;

public class SupplierCardDto
{
    public int Id { get; set; }
    public required string CompanyName { get; set; }
    public required string AddressLine { get; set; }
    public required string PostalCode { get; set; }
    public required string City { get; set; }
    public required string Country { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
}
