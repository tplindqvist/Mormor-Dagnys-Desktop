using System;
using MormorDagnys.Desktop.Enums;
using MormorDagnys.Desktop.ViewModels;

namespace MormorDagnys.Desktop.Factories;

public class PageViewFactory(Func<PageViewsEnum, ViewModelBase> factory)
{
    public ViewModelBase LoadPageViewModel(PageViewsEnum pageName) => factory(pageName);
}