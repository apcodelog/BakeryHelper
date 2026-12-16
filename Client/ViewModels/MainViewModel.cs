using Client.Enums;
using Client.Factories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly PageViewFactory _pageViewFactory;
    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; } = new SuppliersViewModel(); // Just placeholder actaual start view set in constructor

    public MainViewModel(PageViewFactory pageViewFactory)
    {
        _pageViewFactory = pageViewFactory;
        GoToIngredients();
    }

    [RelayCommand]
    private void GoToIngredients() => CurrentView = _pageViewFactory!.LoadPageViewModel(PageViewEnum.Ingredients);
    [RelayCommand]
    private void GoToSuppliers() => CurrentView = _pageViewFactory!.LoadPageViewModel(PageViewEnum.Suppliers);
}
