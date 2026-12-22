using System;
using Microsoft.Extensions.DependencyInjection;
using MormorDagnys.Core.Entities;
using MormorDagnys.Core.Interfaces;
using MormorDagnys.Desktop.Enums;
using MormorDagnys.Desktop.Factories;
using MormorDagnys.Desktop.ViewModels;
using MormorDagnys.Infrastructure.Repositories;

namespace MormorDagnys.Desktop.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainViewModel>();
        collection.AddSingleton<PageViewFactory>();
        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<SuppliersViewModel>();
        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(provider => pageName => pageName switch

        {
            PageViewsEnum.Home => provider.GetRequiredService<HomeViewModel>(),
            PageViewsEnum.Suppliers => provider.GetRequiredService<SuppliersViewModel>(),
            _ => throw new InvalidOperationException()
        });
    }
}