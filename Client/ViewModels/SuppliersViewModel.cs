using System;
using System.Collections.Generic;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial List<SupplierListDto> Suppliers { get; set; }

    [ObservableProperty]
    public partial bool IsInfoBoxVisible { get; set; }

    [ObservableProperty]
    public partial SupplierCardDto? SelectedSupplier { get; set; }

    public SuppliersViewModel()
    {
        Suppliers = 
        [
            new SupplierListDto(1, "Company A", "joe@companya.example"),
            new SupplierListDto(2, "Company B", "doe@companyb.example"),
            new SupplierListDto(3, "Company C", "steve@companyc.example")
        ];
        IsInfoBoxVisible = false;
    }

    [RelayCommand]
    private void ShowSupplierDetails(int id)
    {
        SelectedSupplier = new SupplierCardDto
        {
            CompanyName = "Cool co.",
            AddressLine = "Big street 10",
            PostalCode = "12345",
            City = "Smalltown",
            Country = "Sweden",

            Name = "Joe Doe",
            Email = "joe.doe@example.test",
            Phone = "+46 00 00 00"
        };
        IsInfoBoxVisible = true;
    }

    [RelayCommand]
    private void HideSupplierDetails()
    {
        IsInfoBoxVisible = false;
        SelectedSupplier = null;
    }
}
