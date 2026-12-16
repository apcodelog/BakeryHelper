using System;
using Client.Enums;
using Client.Interfaces;
using Client.ViewModels;

namespace Client.Factories;

public class PageViewFactory : IPageViewFactory
{
    private readonly Func<PageViewEnum, ViewModelBase> _pageFactory;
    public PageViewFactory(Func<PageViewEnum, ViewModelBase> pageFactory)
    {
        _pageFactory = pageFactory;
    }

    public ViewModelBase LoadPageViewModel(PageViewEnum page)
    {
        return _pageFactory.Invoke(page);
    }
}
