using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using MormorDagnys.Core.Entities;
using MormorDagnys.Core.Interfaces;
using MormorDagnys.Desktop.DTOs;
using MormorDagnys.Desktop.Extensions;
using MormorDagnys.Desktop.Interfaces;

namespace MormorDagnys.Desktop.ViewModels;

public partial class IngredientsViewModel : ViewModelBase
{
    [ObservableProperty] public partial ObservableCollection<IngredientListDto> Ingredients { get; set; } = [];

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
}