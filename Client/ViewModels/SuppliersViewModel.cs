using System;
using System.Collections.Generic;
using Client.DTOs;
using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase, IListView<SupplierListDto, SupplierCardDto>
{
    [ObservableProperty]
    public partial List<SupplierListDto> Items { get; set; }

    [ObservableProperty]
    public partial bool IsInfoBoxVisible { get; set; }

    [ObservableProperty]
    public partial SupplierCardDto? SelectedItem { get; set; }

    public SuppliersViewModel()
    {
        Items = 
        [
            new SupplierListDto{ Id = 1, CompanyName = "Company A", Email = "joe@companya.example" },
            new SupplierListDto{ Id = 2, CompanyName = "Company B", Email = "doe@companyb.example" },
            new SupplierListDto{ Id = 3, CompanyName = "Company C", Email = "steve@companyc.example"}
        ];
        IsInfoBoxVisible = false;
    }

    [RelayCommand]
    private void ShowItemDetails(int id)
    {
        SelectedItem = new SupplierCardDto
        {
            Id = 4,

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
    private void HideItemDetails()
    {
        IsInfoBoxVisible = false;
        SelectedItem = null;
    }
}
