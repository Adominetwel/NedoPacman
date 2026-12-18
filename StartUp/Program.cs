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
using Presentation;
using StartUp;

namespace NedoPacmanVuZ.Startup
{
    class Program
    {
        private static readonly string ConnectionString = "Host=localhost;Port=5432;Database=nedo_pacman_db;Username=postgres;Password=6752;";

        static void Main(string[] args)
        {
            var kernel = new StandardKernel(new GameModule(ConnectionString));
            var appPresenter = kernel.Get<AppPresenter>();
            appPresenter.Run();
            Thread.Sleep(Timeout.Infinite);
        }
    }
}