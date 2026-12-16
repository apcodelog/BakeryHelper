using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Client.DTOs;
using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class IngredientsViewModel : ViewModelBase, IListView<IngredientListDto, IngredientCardDto>
{
    [ObservableProperty] public partial bool IsInfoBoxVisible { get; set; }
    [ObservableProperty] public partial IngredientCardDto? SelectedItem { get; set; }
    [ObservableProperty] public partial ObservableCollection<IngredientListDto> Items { get; set; }

    [ObservableProperty] public partial ObservableCollection<string> Suppliers { get; set; }
    [ObservableProperty] public partial string SelectedSupplier { get; set; }

    public IngredientsViewModel()
    {
        Items =
        [
            new IngredientListDto{ Id = 1, ItemNumber = "1111", ProductName = "Mjök", Supplier="Fjellmat AS", CurrentQuantity = "10 frp", Status = "I lager" },
            new IngredientListDto{ Id = 10, ItemNumber = "1010", ProductName = "Grädde", Supplier="Fjellmat AS", CurrentQuantity = "22 frp", Status = "I lager" },
            new IngredientListDto{ Id = 2, ItemNumber = "2222", ProductName = "Smör", Supplier="Lantmännen AB", CurrentQuantity = "2 frp", Status = "Beställt" },
            new IngredientListDto{ Id = 3, ItemNumber = "3333", ProductName = "Mjöl", Supplier="Saknas", CurrentQuantity = "4 frp", Status = "Bör beställas" }
        ];

        Suppliers = [ "Alla leverantörer" ];
        SelectedSupplier = Suppliers[0];
        foreach (var s in Items.Select(c => c.Supplier).Distinct())
            Suppliers.Add(s);
    }

    [RelayCommand]
    private async Task ShowItemDetailsAsync(int id)
    {
        SelectedItem = new IngredientCardDto
        {
            Id = 4,
            ItemNumber = "4444"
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
