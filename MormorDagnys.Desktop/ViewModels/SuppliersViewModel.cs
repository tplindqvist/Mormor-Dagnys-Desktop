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

public partial class SuppliersViewModel : ViewModelBase
{
    [ObservableProperty] public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    private readonly IGenericRepository<Supplier> _supplierRepository;

    private readonly IDialogService _dialogService;

    public SuppliersViewModel(IGenericRepository<Supplier> supplierRepository, IDialogService dialogService)
    {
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
    private async Task DeleteSupplierAsync(int id)
    {
        var confirmed =
            await _dialogService.Confirm("Vill du verkligen ta bort leverantören? Obs! Råvarorna kommer finnas kvar.");
        if (!confirmed) return;

        try
        {
            var supplier = await _supplierRepository.FindByIdAsync(id);
            if (supplier == null) return;

            _supplierRepository.Delete(supplier);
            await _supplierRepository.SaveAllAsync();
            await LoadSuppliersAsync();
        }
        catch (Exception)
        {
            await _dialogService.ShowDeleteError();
        }
    }
}