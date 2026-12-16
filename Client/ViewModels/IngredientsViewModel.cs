using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Client.DTOs;
using Client.Extensions;
using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Specifications;

namespace Client.ViewModels;

public partial class IngredientsViewModel : ViewModelBase, IListView<IngredientListDto, IngredientCardDto>
{
    private IGenericRepository<Ingredient> _repo;

    [ObservableProperty] public partial bool IsInfoBoxVisible { get; set; }
    [ObservableProperty] public partial IngredientCardDto? SelectedItem { get; set; }
    [ObservableProperty] public partial ObservableCollection<IngredientListDto> Items { get; set; }

    [ObservableProperty] public partial ObservableCollection<string> Suppliers { get; set; } = [];
    [ObservableProperty] public partial ObservableCollection<string> SuppliersWithAll { get; set; } = [];
    [ObservableProperty] public partial string SelectedSupplier { get; set; } = "";

    [ObservableProperty] public partial ObservableCollection<string> Units { get; set; }


    public IngredientsViewModel(IGenericRepository<Ingredient> repo, IGenericRepository<Unit> unitRepo)
    {
        _repo = repo;

        Items =
        [
            new IngredientListDto{ Id = 1, ItemNumber = "1111", ProductName = "Mjök", Supplier="Fjellmat AS", CurrentQuantity = "10 frp", Status = "I lager" },
            new IngredientListDto{ Id = 10, ItemNumber = "1010", ProductName = "Grädde", Supplier="Fjellmat AS", CurrentQuantity = "22 frp", Status = "I lager" },
            new IngredientListDto{ Id = 2, ItemNumber = "2222", ProductName = "Smör", Supplier="Lantmännen AB", CurrentQuantity = "2 frp", Status = "Beställt" },
            new IngredientListDto{ Id = 3, ItemNumber = "3333", ProductName = "Mjöl", Supplier="Saknas", CurrentQuantity = "4 frp", Status = "Bör beställas" }
        ];

        _ = LoadUnitsAsync(unitRepo);
        _ = LoadItemsAsync();
    }

    private void ReloadSuppliersList()
    {
        Suppliers = [];
        SuppliersWithAll = [ "Alla leverantörer" ];
        SelectedSupplier = SuppliersWithAll[0];
        foreach (var s in Items.Select(c => c.Supplier).Distinct().OrderBy(c => c))
        {
            Suppliers.Add(s);
            SuppliersWithAll.Add(s);
        }
    }

    private async Task LoadUnitsAsync(IGenericRepository<Unit> unitRepo)
    {
        try
        {
            var entities = await unitRepo.ListAsync(new UnitSpecification());
            Units = new ObservableCollection<string>(entities.Select(c => c.Name));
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
            var entities = await _repo.ListAsync(new IngredientSpecification());
            Items = new ObservableCollection<IngredientListDto>(entities.Select(c => c.MapToList()));

            ReloadSuppliersList();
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
