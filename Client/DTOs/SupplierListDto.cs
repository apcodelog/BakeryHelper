namespace Client.DTOs;

public class SupplierListDto(int id, string companyName, string email)
{
    public int Id { get; set; } = id;
    public string CompanyName { get; set; } = companyName;
    public string Email { get; set; } = email;
}
