using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MormorDagnys.Core.Entities;
using MormorDagnys.Core.Interfaces;
using MormorDagnys.Desktop.DTOs;
using MormorDagnys.Desktop.Extensions;
using MormorDagnys.Desktop.Interfaces;

namespace MormorDagnys.Desktop.ViewModels;

public partial class AddIngredientViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string Sku { get; set; } = string.Empty;
    [ObservableProperty] public partial string KgPrice { get; set; } = string.Empty;
    [ObservableProperty] public partial string Stock { get; set; } = string.Empty;
    [ObservableProperty] public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];
    [ObservableProperty] public partial SupplierListDto? SelectedSupplier { get; set; }

    private readonly IGenericRepository<Ingredient> _ingredientRepository;
    private readonly IGenericRepository<Supplier> _supplierRepository;
    private readonly IDialogService _dialogService;

    public AddIngredientViewModel(
        IGenericRepository<Ingredient> ingredientRepository,
        IGenericRepository<Supplier> supplierRepository,
        IDialogService dialogService)
    {
        _ingredientRepository = ingredientRepository;
        _supplierRepository = supplierRepository;
        _dialogService = dialogService;
        _ = LoadSuppliersAsync();
    }

    private async Task LoadSuppliersAsync()
    {
        IsLoading = true;
        try
        {
            var suppliers = await _supplierRepository.ListAllAsync();
            Suppliers = new ObservableCollection<SupplierListDto>(suppliers.Select(s => s.MapToListDto()));
        }
        catch (Exception)
        {
            await _dialogService.ShowLoadError();
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Sku) || SelectedSupplier == null)
        {
            await _dialogService.ShowMessage("Fyll i alla fält och välj en leverantör");
            return;
        }

        if (!decimal.TryParse(KgPrice, out decimal price))
        {
            await _dialogService.ShowMessage("Priset måste vara ett tal, t.ex. 12,50");
            return;
        }

        if (!decimal.TryParse(Stock, out decimal stock))
        {
            await _dialogService.ShowMessage("Lagret måste vara ett tal, t.ex. 25");
            return;
        }

        try
        {
            var ingredients = await _ingredientRepository.ListAllAsync();
            if (ingredients.Any(i => i.Sku == Sku))
            {
                await _dialogService.ShowMessage("Det finns redan en råvara med det artikelnumret");
                return;
            }

            var ingredient = new Ingredient
            {
                Name = Name,
                Sku = Sku,
                KgPrice = price,
                Stock = stock,
                SupplierId = SelectedSupplier.Id
            };

            _ingredientRepository.Add(ingredient);
            await _ingredientRepository.SaveAllAsync();
            ClearForm();
            await _dialogService.ShowMessage("Råvaran sparades");
        }
        catch (Exception)
        {
            await _dialogService.ShowMessage("Något gick fel, råvaran sparades inte");
        }
    }

    private void ClearForm()
    {
        Name = string.Empty;
        Sku = string.Empty;
        KgPrice = string.Empty;
        Stock = string.Empty;
        SelectedSupplier = null;
    }
}