using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MormorDagnys.Desktop.Enums;
using MormorDagnys.Desktop.Factories;

namespace MormorDagnys.Desktop.ViewModels;

public partial class MainViewModel(PageViewFactory pageViewFactory) : ViewModelBase
{
    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; } = pageViewFactory.LoadPageViewModel(PageViewsEnum.Home);

    [RelayCommand]
    private void GoToHome() => CurrentView = pageViewFactory.LoadPageViewModel(PageViewsEnum.Home);

    [RelayCommand]
    private void GoToSuppliers() => CurrentView = pageViewFactory.LoadPageViewModel(PageViewsEnum.Suppliers);
    
    [RelayCommand]
    private void GoToAddSupplier() => CurrentView = pageViewFactory.LoadPageViewModel(PageViewsEnum.AddSupplier);
    
    [RelayCommand]
    private void GoToIngredients() => CurrentView = pageViewFactory.LoadPageViewModel(PageViewsEnum.Ingredients);
    
    [RelayCommand]
    private void GoToAddIngredient() => CurrentView = pageViewFactory.LoadPageViewModel(PageViewsEnum.AddIngredient);
}