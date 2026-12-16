using CommunityToolkit.Mvvm.ComponentModel;

namespace MormorDagnys.Desktop.ViewModels;

public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    public partial bool IsLoading { get; set; }
}
