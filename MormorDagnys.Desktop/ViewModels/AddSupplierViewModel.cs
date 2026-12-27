using System;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MormorDagnys.Core.Entities;
using MormorDagnys.Core.Interfaces;
using MormorDagnys.Desktop.Interfaces;

namespace MormorDagnys.Desktop.ViewModels;

public partial class AddSupplierViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string ContactPerson { get; set; } = string.Empty;
    [ObservableProperty] public partial string Phone { get; set; } = string.Empty;
    [ObservableProperty] public partial string Email { get; set; } = string.Empty;
    [ObservableProperty] public partial string AddressLine { get; set; } = string.Empty;
    [ObservableProperty] public partial string ZipCode { get; set; } = string.Empty;
    [ObservableProperty] public partial string CityName { get; set; } = string.Empty;

    private readonly IGenericRepository<Supplier> _supplierRepository;
    private readonly IGenericRepository<PostalCode> _postalCodeRepository;
    private readonly IGenericRepository<City> _cityRepository;
    private readonly IDialogService _dialogService;

    public AddSupplierViewModel(
        IGenericRepository<Supplier> supplierRepository,
        IGenericRepository<PostalCode> postalCodeRepository,
        IGenericRepository<City> cityRepository,
        IDialogService dialogService)
    {
        _supplierRepository = supplierRepository;
        _postalCodeRepository = postalCodeRepository;
        _cityRepository = cityRepository;
        _dialogService = dialogService;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (HasEmptyFields())
        {
            await _dialogService.ShowMessage("Fyll i alla fält");
            return;
        }

        if (ZipCode.Length != 5)
        {
            await _dialogService.ShowMessage("Postnumret ska vara 5 siffror, utan mellanslag");
            return;
        }

        try
        {
            var suppliers = await _supplierRepository.ListAllAsync();
            if (suppliers.Any(s => s.Name == Name))
            {
                await _dialogService.ShowMessage("Det finns redan en leverantör med det namnet");
                return;
            }

            var supplier = new Supplier
            {
                Name = Name,
                ContactPerson = ContactPerson,
                Phone = Phone,
                Email = Email,
                Address = new Address
                {
                    AddressLine = AddressLine,
                    PostalCode = await FindOrCreatePostalCodeAsync()
                }
            };

            _supplierRepository.Add(supplier);
            await _supplierRepository.SaveAllAsync();
            ClearForm();
            await _dialogService.ShowMessage("Leverantören sparades.");
        }
        catch (Exception)
        {
            await _dialogService.ShowMessage("Något gick fel, leverantören sparades inte.");
        }
    }

    private async Task<PostalCode> FindOrCreatePostalCodeAsync()
    {
        var postalCodes = await _postalCodeRepository.ListAllAsync();
        var existingPostalCode = postalCodes.FirstOrDefault(p => p.ZipCode == ZipCode);
        if (existingPostalCode is not null)
        {
            return existingPostalCode;
        }

        var cities = await _cityRepository.ListAllAsync();
        var city = cities.FirstOrDefault(c => c.Name == CityName);
        if (city is null)
        {
            city = new City { Name = CityName };
        }

        return new PostalCode { ZipCode = ZipCode, City = city };
    }

    private bool HasEmptyFields()
    {
        return string.IsNullOrWhiteSpace(Name)
               || string.IsNullOrWhiteSpace(ContactPerson)
               || string.IsNullOrWhiteSpace(Phone)
               || string.IsNullOrWhiteSpace(Email)
               || string.IsNullOrWhiteSpace(AddressLine)
               || string.IsNullOrWhiteSpace(ZipCode)
               || string.IsNullOrWhiteSpace(CityName);
    }

    private void ClearForm()
    {
        Name = string.Empty;
        ContactPerson = string.Empty;
        Phone = string.Empty;
        Email = string.Empty;
        AddressLine = string.Empty;
        ZipCode = string.Empty;
        CityName = string.Empty;
    }
}