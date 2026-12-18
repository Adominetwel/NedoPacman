using ConsoleView.ConsoleView;
using DAL.Dapper;
using DAL.EntityFramework;
using DAL.Repository;
using DAL.UnitOfWork;
using Model.Model.GameLogic;
using Model.Model.User;
using NedoPacmanVuZ.Model.Entities;
using NedoPacmanVuZ.Model.Entities.Collectibles;
using NedoPacmanVuZ.Model.Factories;
using NedoPacmanVuZ.Model.MainLogic;
using NedoPacmanVuZ.View;
using NedoPacmanVuZ.View.ConsoleView;
using Ninject;
using StartUp;
using ViewModel;
using System.Windows;
using WpfView;
namespace NedoPacmanVuZ.Startup
{
    class Program
    {
        private static readonly string ConnectionString = "Host=localhost;Port=5432;Database=nedo_pacman_db;Username=postgres;Password=6752;";
        [STAThread]
        static void Main(string[] args)
        {
            using IKernel kernel = new StandardKernel(new GameModule(ConnectionString));
            var vmManager = kernel.Get<ViewModelManager>();

            var views = new Dictionary<string, (string Name, Action Launch)>
            {
                ["1"] = ("Консольная версия (ConsoleView)", () => RunConsole(vmManager)),
                ["2"] = ("Оконная версия (WpfView)", () => RunWpf(vmManager))
            };
            Console.WriteLine("Выберите режим отображения:");
            foreach (var item in views)
            {
                Console.WriteLine($"{item.Key}. {item.Value.Name}");
            }
            while (true)
            {
                Console.Write("\nВаш выбор: ");
                string? choice = Console.ReadLine()?.Trim();

                if (choice != null && views.TryGetValue(choice, out var selectedView))
                {
                    Console.Clear();
                    selectedView.Launch();
                    break;
                }

                Console.WriteLine("Неверный ввод. Введите 1 или 2.");
            }
        }
        private static void RunConsole(ViewModelManager vmManager)
        {
            var host = new ConsoleAppHost(vmManager);
            host.Run();
            using var exitEvent = new ManualResetEvent(false);
            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                exitEvent.Set();
            };
            exitEvent.WaitOne();
        }
        private static void RunWpf(ViewModelManager vmManager)
        {
            var app = new Application();
            app.Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/WpfView;component/ViewTemplates.xaml", UriKind.Absolute)
            });
            var mainWindow = new MainWindow
            {
                DataContext = vmManager
            };
            app.Run(mainWindow);
        }
    }
}