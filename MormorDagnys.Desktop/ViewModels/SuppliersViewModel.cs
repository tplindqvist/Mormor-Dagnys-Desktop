using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using MormorDagnys.Core.Entities;
using MormorDagnys.Core.Interfaces;
using MormorDagnys.Desktop.DTOs;
using MormorDagnys.Desktop.Extensions;

namespace MormorDagnys.Desktop.ViewModels;

public partial class SuppliersViewModel : ViewModelBase
{
    [ObservableProperty] public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    private readonly IGenericRepository<Supplier> _supplierRepository;

    public SuppliersViewModel(IGenericRepository<Supplier> supplierRepository)
    {
        _supplierRepository = supplierRepository;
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
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
        
    }
}