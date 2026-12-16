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
using Infrastructure.Helpers;
using Infrastructure.Interfaces;
using Infrastructure.Specifications;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase, IListView<SupplierListDto, SupplierCardDto>
{
    private IGenericRepository<Supplier> _repo;
    private IGenericRepository<Address> _repoAddress;
    private AddressHelper _addressHelper;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Items { get; set; }

    [ObservableProperty]
    public partial bool IsInfoBoxVisible { get; set; }
    
    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(InfoBoxTitle))]
    public partial bool IsInfoBoxForNewSupplier { get; set; } = true;
    public string InfoBoxTitle => IsInfoBoxForNewSupplier ? "Ny leverantör" : "Företagsinformation";
    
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
        ShowItemDetailsForNew();
    }

    public SuppliersViewModel(IGenericRepository<Supplier> repo, IGenericRepository<Address> repoAddress, AddressHelper addressHelper)
    {
        Items = [];
        _repo = repo;
        _repoAddress = repoAddress;
        _addressHelper = addressHelper;
        _ = LoadItemsAsync();
    }

    [RelayCommand]
    private async Task LoadItemsAsync()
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
    private void ShowItemDetailsForNew()
    {
        SelectedItem = new SupplierCardDto
        {
            Id = 100,
            CompanyName = "Test company",
            AddressLine = "Big Street 1",
            PostalCode = "1234",
            City = "Oslo",
            Country = "Norway",
            FirstName = "Petter",
            LastName = "Stordalen",
            Email = "petter@example.test",
            Phone = "+47 700 10 10"
        };
        IsInfoBoxForNewSupplier = true;
        IsInfoBoxVisible = true;
    }

    [RelayCommand]
    private async Task AddSupplier()
    {
        try
        {
            if (SelectedItem == null)
                throw new Exception("Should not be null");

            _repo.Add(new Supplier()
            {
                Name = SelectedItem.CompanyName,
                Address = await _addressHelper.GetAddress(SelectedItem.AddressLine, SelectedItem.PostalCode, SelectedItem.City, SelectedItem.Country),
                // TODO check if contact with email already exists
                ContactInfo = new ContactInfo()
                {
                    FirstName = SelectedItem.FirstName,
                    LastName = SelectedItem.LastName,
                    Email = SelectedItem.Email,
                    Phone = SelectedItem.Phone
                }
            });
            await _repo.SaveAllAsync();
            await LoadItemsAsync();
            IsInfoBoxVisible = false;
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
            IsInfoBoxForNewSupplier = false;
            IsInfoBoxVisible = true;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    [RelayCommand]
    private void HideItemDetails()
    {
        IsInfoBoxVisible = false;
        SelectedItem = null;
    }
}
