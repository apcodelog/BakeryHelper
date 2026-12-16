using System;
using Client.Enums;
using Client.Factories;
using Client.ViewModels;
using Infrastructure.Helpers;
using Infrastructure.Interfaces;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainViewModel>();
        collection.AddSingleton<PageViewFactory>();

        collection.AddTransient<IngredientsViewModel>();
        collection.AddTransient<SuppliersViewModel>();
        collection.AddTransient<AddressHelper>();

        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        collection.AddSingleton<Func<PageViewEnum, ViewModelBase>>(c => name => name switch
        {
            PageViewEnum.Ingredients => c.GetRequiredService<IngredientsViewModel>(),
            PageViewEnum.Suppliers => c.GetRequiredService<SuppliersViewModel>(),
            _ => throw new InvalidOperationException()
        });
    }

    
}
