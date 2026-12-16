using System.Collections.Generic;
using Client.DTOs;
using CommunityToolkit.Mvvm.Input;

namespace Client.Interfaces;

public interface IListView<TList, TCard> 
    where TList : BaseDto
    where TCard : BaseDto
{
    bool IsInfoBoxVisible { get; set; }
    TCard? SelectedItem { get; set; }
    List<TList> Items { get; set; }
    IRelayCommand<int> ShowItemDetailsCommand { get; }
    IRelayCommand HideItemDetailsCommand { get; }
}
