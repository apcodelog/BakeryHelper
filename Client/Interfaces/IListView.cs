using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.Input;

namespace Client.Interfaces;

public interface IListView<TList, TCard> 
    where TList : BaseDto
    where TCard : BaseDto
{
    bool IsInfoBoxVisible { get; set; }
    TCard? SelectedItem { get; set; }
    ObservableCollection<TList> Items { get; set; }
    IAsyncRelayCommand<int> ShowItemDetailsCommand { get; }
    IRelayCommand HideItemDetailsCommand { get; }
}
