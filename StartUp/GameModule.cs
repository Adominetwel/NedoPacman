using ConsoleView.ConsoleView;
using DAL.Dapper;
using DAL.EntityFramework;
using DAL.Repository;
using DAL.UnitOfWork;
using Model.Model.Factories;
using Model.Model.GameLogic;
using Model.Model.User;
using NedoPacmanVuZ.Model.Entities;
using NedoPacmanVuZ.Model.Entities.Collectibles;
using NedoPacmanVuZ.Model.Factories;
using NedoPacmanVuZ.Model.MainLogic;
using NedoPacmanVuZ.View;
using NedoPacmanVuZ.View.ConsoleView;
using Ninject;
using Ninject.Modules;
using Shared.ViewInterfaces;
using Startup;
using System;
using System.Collections.Generic;
using System.Text;
using ViewModel;
namespace StartUp
{
    public class GameModule : NinjectModule
    {
        private readonly string _connectionString;
        public GameModule(string connectionString)
        {
            _connectionString = connectionString;
        }
        public override void Load()
        {
            Bind<BaseUnitOfWork>().ToSelf().InSingletonScope().WithConstructorArgument("connectionString", _connectionString);
            Bind<IDapperContextProvider>().ToMethod(ctx => ctx.Kernel.Get<BaseUnitOfWork>()).InSingletonScope();
            Bind<IEfContextProvider>().ToMethod(ctx => ctx.Kernel.Get<BaseUnitOfWork>()).InSingletonScope();
            Bind<IUnitOfWork>().ToMethod(ctx => ctx.Kernel.Get<BaseUnitOfWork>()).InSingletonScope();
            Bind<IRepository<User>>().To<EfUserRepository>().InSingletonScope();
            Bind<ILevelRepository>().ToMethod(ctx =>
            {
                var dapper = ctx.Kernel.Get<IDapperContextProvider>();
                return new LevelRepository(dapper, 0);
            }).InSingletonScope();
            Bind<IGameWorldFactory>().To<GameWorldFactory>().InSingletonScope();
            Bind<IObjectFactory<CollectibleItem>>().To<ObjectFactory<CollectibleItem>>().InSingletonScope();
            Bind<IObjectFactory<Ghost>>().To<ObjectFactory<Ghost>>().InSingletonScope();
            Bind<ICollisionService>().To<CollisionService>().InSingletonScope();
            Bind<IViewModelFactory>().To<ViewModelFactory>().InSingletonScope();
            Bind<ViewModelManager>().ToSelf().InSingletonScope();
        }
    }
}
