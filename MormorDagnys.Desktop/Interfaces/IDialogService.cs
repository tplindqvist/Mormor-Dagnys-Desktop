using System.Threading.Tasks;

namespace MormorDagnys.Desktop.Interfaces;

public interface IDialogService
{
    Task<bool> Confirm(string message);
    Task ShowMessage(string message);
    Task ShowLoadError(); 
    Task ShowDeleteError();
}