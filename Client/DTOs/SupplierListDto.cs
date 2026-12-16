namespace Client.DTOs;

public class SupplierListDto() : BaseDto
{
    public required string CompanyName { get; set; }
    public required string Email { get; set; }
}
