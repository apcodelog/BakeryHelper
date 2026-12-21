using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Helpers;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase, IListView<SupplierListDto, SupplierCardDto>
{
    private IGenericRepository<Supplier> _repo;
    private IGenericRepository<ContactInfo> _repoContact;
    private AddressHelper _addressHelper;

    public ObservableCollection<SupplierListDto> Items { get; } = [];

    [ObservableProperty]
    public partial bool IsInfoBoxVisible { get; set; }
    
    [ObservableProperty]
    public partial bool IsInfoBoxForNewItem { get; set; } = true;
    
    [ObservableProperty]
    public partial SupplierCardDto? SelectedItem { get; set; }

    [ObservableProperty]
    public partial string SearchValue { get; set; } = "";

    /* Constructor for preview 
    public SuppliersViewModel()
    {
        PageTitle = "Leverantörer";
        Items = 
        [
            new SupplierListDto{ Id = 1, CompanyName = "Company A", Email = "joe@companya.example" },
            new SupplierListDto{ Id = 2, CompanyName = "Company B", Email = "doe@companyb.example" },
            new SupplierListDto{ Id = 3, CompanyName = "Company C", Email = "steve@companyc.example"}
        ];
        _ = ShowItemDetailsForNew();
    }
    */

    public SuppliersViewModel(IGenericRepository<Supplier> repo, IGenericRepository<ContactInfo> repoContact, AddressHelper addressHelper)
    {
        PageTitle = "Leverantörer";
        Items = [];
        _repo = repo;
        _repoContact = repoContact;
        _addressHelper = addressHelper;
        _ = LoadItemsAsync();
    }

    [RelayCommand]
    private async Task LoadItemsAsync()
    {
        try
        {
            var entities = await _repo.ListAsync(new SupplierSpecification(SearchValue));
            Items.ReplaceAll(entities.Select(c => c.MapToList()));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    [RelayCommand]
    private async Task SaveItem()
    {
        try
        {
            if (SelectedItem == null)
                throw new Exception("Should not be null");

            var contactInfo = (await _repoContact.ListAsync(new ContactInfoSpecification())).FirstOrDefault(c => c.Email == SelectedItem.Email) ?? new ContactInfo()
            {
                FirstName = SelectedItem.FirstName,
                LastName = SelectedItem.LastName,
                Email = SelectedItem.Email,
                Phone = SelectedItem.Phone
            };
            var address = await _addressHelper.GetAddress(SelectedItem.AddressLine, SelectedItem.PostalCode, SelectedItem.City, SelectedItem.Country);
            if (IsInfoBoxForNewItem)
            {
                _repo.Add(new Supplier()
                {
                    Name = SelectedItem.CompanyName,
                    Address = address,
                    ContactInfo = contactInfo
                });
            }
            else
            {
                var entity = await _repo.FindByIdAsync(SelectedItem.Id) ?? throw new Exception("Item not found.");
                entity.Name = SelectedItem.CompanyName;
                entity.Address = address;
                entity.ContactInfo = contactInfo;
                _repo.Update(entity);
            }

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
    private async Task RemoveItem()
    {
        try
        {
            var entity = await _repo.FindByIdAsync(SelectedItem!.Id);
            _repo.Delete(entity!);
            // WISH clean up unused address and contact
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
    private async Task ShowItemDetailsForNew()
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
        IsInfoBoxForNewItem = true;
        IsInfoBoxVisible = true;
    }

    [RelayCommand]
    private async Task ShowItemDetailsAsync(int id)
    {
        try
        {
            var entity = await _repo.FindByIdAsync(id) ?? throw new Exception("Item not found");
            SelectedItem = entity.MapToCard();
            IsInfoBoxForNewItem = false;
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
