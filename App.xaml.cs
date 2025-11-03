using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Assignment_11._1.Data;
using Assignment_11._1.Services;



namespace Assignment_11._1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider serviceProvider;
        // mvc , mvvm frameworks use this pattern of dependency injection
        public App()
        {
            ServiceCollection services = new ServiceCollection();
            services.AddDbContext<BookContext>(options =>
            {
                options.UseSqlite("Data Source=products.db");
            }
            );

            services.AddSingleton<MainWindow>();
            services.AddSingleton<Services.ICRUD, Services.CRUD>();// interface,implementation
            serviceProvider = services.BuildServiceProvider();
        }
        private void OnStartup(object sender, StartupEventArgs e)
        {
            var mainWindow = serviceProvider.GetService<MainWindow>();
            mainWindow.Show();
            //base.OnStartup(e);
        }
    }
}


