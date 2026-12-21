using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Enums;
using Client.Extensions;
using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class IngredientsViewModel : ViewModelBase, IListView<IngredientListDto, IngredientCardDto>
{
    private IGenericRepository<Ingredient> _repo;
    private IGenericRepository<Supplier> _supplierRepo;
    private IGenericRepository<Unit> _unitRepo;

    [ObservableProperty]
    public partial bool IsInfoBoxVisible { get; set; }
    
    [ObservableProperty]
    public partial bool IsInfoBoxForNewItem { get; set; }

    [ObservableProperty]
    public partial IngredientCardDto? SelectedItem { get; set; }

    public ObservableCollection<IngredientListDto> Items { get; } = [];

    
    [ObservableProperty]
    public partial string SearchValue { get; set; } = "";

    public ObservableCollection<SupplierFilterDto> FilterSuppliers { get; } = [];
    public ObservableCollection<SupplierFilterDto> CardSuppliers { get; } = [];

    [ObservableProperty]
    public partial SupplierFilterDto FilterSelectedSupplier { get; set; } = new SupplierFilterDto() { Id = null, Name = "Error", FilterType = SupplierFilterTypeEnum.ShowAllIncludingUnassigned };

    [ObservableProperty]
    public partial ObservableCollection<UnitDropdownListDto> Units { get; set; } = [];

    /* Constructor for preview
    public IngredientsViewModel()
    {
        PageTitle = "Ingredienser";
        Items =
        [
            new IngredientListDto{ Id = 1, ItemNumber = "1111", ProductName = "Mjök", Supplier="Fjellmat AS", CurrentQuantity = "10 frp", Status = "I lager" },
            new IngredientListDto{ Id = 10, ItemNumber = "1010", ProductName = "Grädde", Supplier="Fjellmat AS", CurrentQuantity = "22 frp", Status = "I lager" },
            new IngredientListDto{ Id = 2, ItemNumber = "2222", ProductName = "Smör", Supplier="Lantmännen AB", CurrentQuantity = "2 frp", Status = "Beställt" },
            new IngredientListDto{ Id = 3, ItemNumber = "3333", ProductName = "Mjöl", Supplier="Saknas", CurrentQuantity = "4 frp", Status = "Bör beställas" }
        ];

        _ = ShowItemDetailsForNew();
    }
    */

    public IngredientsViewModel(IGenericRepository<Ingredient> repo, IGenericRepository<Unit> unitRepo, IGenericRepository<Supplier> supplierRepo)
    {
        PageTitle = "Ingredienser";
        _repo = repo;
        _supplierRepo = supplierRepo;
        _unitRepo = unitRepo;
        Init();
    }

    private async void Init()
    {
        await LoadSuppliersAsync();
        await LoadUnitsAsync();
        await LoadItemsAsync();
    }

    private async Task LoadSuppliersAsync()
    {
        try
        {
            var actualSuppliers = (await _supplierRepo.ListAsync(new SupplierSpecification(null))).Select(c => c.MapToFilter());
            
            // Filter
            List<SupplierFilterDto> suppliers =
            [
                new SupplierFilterDto{ Id = null, Name = "alla leverantörer", FilterType = SupplierFilterTypeEnum.ShowAllIncludingUnassigned },
                new SupplierFilterDto{ Id = null, Name = "utan leverantör", FilterType = SupplierFilterTypeEnum.ShowOnlyAllUnassigned }
            ];
            suppliers.AddRange(actualSuppliers);
            FilterSuppliers.ReplaceAll(suppliers);
            FilterSelectedSupplier = FilterSuppliers[0];

            // Card
            CardSuppliers.ReplaceAll(actualSuppliers);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private async Task LoadUnitsAsync()
    {
        try
        {
            Units = new ObservableCollection<UnitDropdownListDto>
            (
                (await _unitRepo.ListAsync(new UnitSpecification()))
                .Select(c => c.MapToDropdownList())
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    [RelayCommand]
    private async Task LoadItemsAsync()
    {
        try
        {
            var entities = await _repo.ListAsync(
                new IngredientSpecification(SearchValue, FilterSelectedSupplier.Id, FilterSelectedSupplier.FilterType == SupplierFilterTypeEnum.ShowOnlyAllUnassigned)
                );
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

            if (IsInfoBoxForNewItem && Items.Any(c => c.ItemNumber == SelectedItem.ItemNumber))
                throw new Exception("Item number already taken");

            if (!decimal.TryParse(SelectedItem.Price, out decimal price))
                throw new Exception("Invalid price");

            if (!decimal.TryParse(SelectedItem.CurrentQuantity, out decimal currentQuantity))
                throw new Exception("Invalid current quantity");

            if (!decimal.TryParse(SelectedItem.OrderTriggerQuantity, out decimal orderTriggerQuantity))
                throw new Exception("Invalid order trigger quantity");

            Unit unit = await _unitRepo.FindByIdAsync(SelectedItem.Unit.Id) ?? throw new Exception("Invalid unit");

            Supplier? supplier = SelectedItem.Supplier.Id == null ? null : await _supplierRepo.FindByIdAsync(SelectedItem.Supplier.Id.Value);

            if (IsInfoBoxForNewItem)
            {
                _repo.Add(new Ingredient()
                {
                    ItemNumber = SelectedItem.ItemNumber,
                    Name = SelectedItem.ProductName,
                    Price = price,
                    CurrentQuantity = currentQuantity,
                    OrderTriggerQuantity = orderTriggerQuantity,
                    Unit = unit,
                    Supplier = supplier,
                });
            }
            else
            {
                var entity = await _repo.FindByIdAsync(SelectedItem.Id) ?? throw new Exception("Item not found");
                entity.ItemNumber = SelectedItem.ItemNumber;
                entity.Name = SelectedItem.ProductName;
                entity.Price = price;
                entity.CurrentQuantity = currentQuantity;
                entity.OrderTriggerQuantity = orderTriggerQuantity;
                entity.Unit = unit;
                entity.Supplier = supplier;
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
        var unit = (await _unitRepo.ListAsync(new UnitSpecification())).FirstOrDefault(c => c.Name == "frp") ??
                    throw new Exception("Default unit 'frp' not found");

        SelectedItem = new Ingredient
        {
            Id = 0,
            ItemNumber = "1234567",
            Name = "Tasty Thing",
            Price = 100,
            CurrentQuantity = 10,
            OrderTriggerQuantity = 20,
            Unit = unit,
            Supplier = null
        }.MapToCard();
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
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        IsInfoBoxForNewItem = false;
        IsInfoBoxVisible = true;
    }
    [RelayCommand]
    private void HideItemDetails()
    {
        IsInfoBoxVisible = false;
        SelectedItem = null;
    }
}
