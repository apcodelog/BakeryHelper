using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Specifications;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase, IListView<SupplierListDto, SupplierCardDto>
{
    private IGenericRepository<Supplier> _repo;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Items { get; set; }

    [ObservableProperty]
    public partial bool IsInfoBoxVisible { get; set; }

    [ObservableProperty]
    public partial SupplierCardDto? SelectedItem { get; set; }

    public SuppliersViewModel(IGenericRepository<Supplier> repo)
    {
        Items = 
        [
            new SupplierListDto{ Id = 1, CompanyName = "Company A", Email = "joe@companya.example" },
            new SupplierListDto{ Id = 2, CompanyName = "Company B", Email = "doe@companyb.example" },
            new SupplierListDto{ Id = 3, CompanyName = "Company C", Email = "steve@companyc.example"}
        ];
        IsInfoBoxVisible = false;

        _repo = repo;
        _ = LoadSuppliersAsync();
    }

    [RelayCommand]
    private async Task LoadSuppliersAsync()
    {
        try
        {
            var entities = await _repo.ListAsync(new SupplierSpecification());
            Items = new ObservableCollection<SupplierListDto>(entities.Select(c => c.MapToList()));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    [RelayCommand]
    private async Task ShowItemDetailsAsync(int id)
    {
        try
        {
            var entity = await _repo.FindByIdAsync(id);
            SelectedItem = entity.MapToCard();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        IsInfoBoxVisible = true;
    }

    [RelayCommand]
    private void HideItemDetails()
    {
        IsInfoBoxVisible = false;
        SelectedItem = null;
    }
}
