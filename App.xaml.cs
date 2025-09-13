using System;
using System.Windows;
using Projet_Bloc4.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Projet_Bloc4.Services;
using Projet_Bloc4.Services.Interfaces;

namespace Projet_Bloc4;

public partial class App : Application
{
    public static IServiceProvider? Services { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        var services = new ServiceCollection();
        
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql("Host=localhost;Database=ProjetBloc4;Username=postgres;Password=cesi"));

        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IServiceService, ServiceService>();
        services.AddScoped<ISiteService, SiteService>();

        Services = services.BuildServiceProvider();

        base.OnStartup(e);
    }
}