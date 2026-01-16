using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using WinApp.Repo;

namespace WinApp;

static class Program
{
    public static IServiceProvider ServiceProvider { get; private set; }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) => {
                
                services.AddDbContext<AppDbContext>();

                
                services.AddScoped<SqlRepo>();

                
                services.AddTransient<RegistrationForm>();
                services.AddTransient<LoginForm>();
            })
            .Build();

        ServiceProvider = host.Services;

       
        var loginForm = ServiceProvider.GetRequiredService<LoginForm>();
        Application.Run(loginForm);
    }
}