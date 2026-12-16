using System.Reflection;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MormorDagnys.Desktop.Helpers;
using MormorDagnys.Desktop.ViewModels;
using MormorDagnys.Desktop.Views;
using MormorDagnys.Infrastructure.Data;

namespace MormorDagnys.Desktop;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        collection.AddServices();

        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());
        var connectionString = builder.Configuration.GetConnectionString("pgsql");

        collection.AddDbContext<MormorDagnysDbContext>(options =>
            options.UseNpgsql(connectionString));

        var serviceProvider = collection.BuildServiceProvider();

        var context = serviceProvider.GetRequiredService<MormorDagnysDbContext>();
        context.Database.Migrate();
        SeedData.AddData(context);

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = serviceProvider.GetRequiredService<MainViewModel>(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}