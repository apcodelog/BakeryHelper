using CommunityToolkit.Mvvm.ComponentModel;

namespace Client.ViewModels;

public partial class ViewModelBase : ObservableObject
{
    public string PageTitle { get; set; } = "Page not found";
}
