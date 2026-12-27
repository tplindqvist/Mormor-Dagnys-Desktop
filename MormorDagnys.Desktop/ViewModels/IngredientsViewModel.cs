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

public partial class IngredientsViewModel : ViewModelBase
{
    [ObservableProperty] public partial ObservableCollection<IngredientListDto> Ingredients { get; set; } = [];
    [ObservableProperty] public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    [ObservableProperty] public partial bool IsEditing { get; set; }
    [ObservableProperty] public partial string EditName { get; set; } = string.Empty;
    [ObservableProperty] public partial string EditKgPrice { get; set; } = string.Empty;
    [ObservableProperty] public partial SupplierListDto? SelectedSupplier { get; set; }

    private int _editingId;

    private readonly IGenericRepository<Ingredient> _ingredientRepository;
    private readonly IGenericRepository<Supplier> _supplierRepository;
    private readonly IDialogService _dialogService;

    public IngredientsViewModel(
        IGenericRepository<Ingredient> ingredientRepository,
        IGenericRepository<Supplier> supplierRepository,
        IDialogService dialogService)
    {
        _ingredientRepository = ingredientRepository;
        _supplierRepository = supplierRepository;
        _dialogService = dialogService;
        _ = LoadIngredientsAsync();
    }

    private async Task LoadIngredientsAsync()
    {
        IsLoading = true;
        try
        {
            var ingredients = await _ingredientRepository.ListAllAsync();
            var suppliers = await _supplierRepository.ListAllAsync();
            Ingredients = new ObservableCollection<IngredientListDto>(
                ingredients.Select(i => i.MapToListDto(suppliers)));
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
    private void EditIngredient(int id)
    {
        var ingredient = Ingredients.FirstOrDefault(i => i.Id == id);
        if (ingredient == null) return;

        _editingId = ingredient.Id;
        EditName = ingredient.Name;
        EditKgPrice = ingredient.KgPrice.ToString();
        SelectedSupplier = Suppliers.FirstOrDefault(s => s.Id == ingredient.SupplierId);
        IsEditing = true;
    }

    [RelayCommand]
    private void CancelEdit()
    {
        IsEditing = false;
    }

    [RelayCommand]
    private async Task SaveIngredientAsync()
    {
        if (SelectedSupplier == null)
        {
            await _dialogService.ShowMessage("Välj en leverantör");
            return;
        }

        if (!decimal.TryParse(EditKgPrice, out decimal price))
        {
            await _dialogService.ShowMessage("Priset måste vara ett tal, t.ex. 12,50");
            return;
        }

        try
        {
            var ingredient = await _ingredientRepository.FindByIdAsync(_editingId);
            if (ingredient == null) return;

            ingredient.KgPrice = price;
            ingredient.SupplierId = SelectedSupplier.Id;

            _ingredientRepository.Update(ingredient);
            await _ingredientRepository.SaveAllAsync();
            IsEditing = false;
            await LoadIngredientsAsync();
            await _dialogService.ShowMessage("Råvaran uppdaterades");
        }
        catch (Exception)
        {
            await _dialogService.ShowMessage("Något gick fel, råvaran uppdaterades inte");
        }
    }
}