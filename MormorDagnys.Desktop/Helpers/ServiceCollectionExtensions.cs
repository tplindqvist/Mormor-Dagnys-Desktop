using System;
using Microsoft.Extensions.DependencyInjection;
using MormorDagnys.Core.Interfaces;
using MormorDagnys.Desktop.Enums;
using MormorDagnys.Desktop.Factories;
using MormorDagnys.Desktop.Interfaces;
using MormorDagnys.Desktop.Services;
using MormorDagnys.Desktop.ViewModels;
using MormorDagnys.Infrastructure.Repositories;

namespace MormorDagnys.Desktop.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainViewModel>();
        collection.AddSingleton<PageViewFactory>();
        collection.AddSingleton<IDialogService, DialogService>();
        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<SuppliersViewModel>();
        collection.AddTransient<AddSupplierViewModel>();
        collection.AddTransient<IngredientsViewModel>();
        collection.AddTransient<AddIngredientViewModel>();
        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(provider => pageName => pageName switch
        {
            PageViewsEnum.Home => provider.GetRequiredService<HomeViewModel>(),
            PageViewsEnum.Suppliers => provider.GetRequiredService<SuppliersViewModel>(),
            PageViewsEnum.AddSupplier => provider.GetRequiredService<AddSupplierViewModel>(),
            PageViewsEnum.Ingredients => provider.GetRequiredService<IngredientsViewModel>(),
            PageViewsEnum.AddIngredient => provider.GetRequiredService<AddIngredientViewModel>(),
            _ => throw new InvalidOperationException()
        });
    }
}