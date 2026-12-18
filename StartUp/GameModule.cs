using ConsoleView.ConsoleView;
using DAL.Dapper;
using DAL.EntityFramework;
using DAL.Repository;
using DAL.UnitOfWork;
using Model.Model.Factories;
using Model.Model.GameLogic;
using Model.Model.User;
using Shared.ViewInterfaces;
using NedoPacmanVuZ.Model.Entities;
using NedoPacmanVuZ.Model.Entities.Collectibles;
using NedoPacmanVuZ.Model.Factories;
using NedoPacmanVuZ.Model.MainLogic;
using NedoPacmanVuZ.View;
using NedoPacmanVuZ.View.ConsoleView;
using Ninject;
using Ninject.Modules;
using Presentation;
using System;
using System.Collections.Generic;
using System.Text;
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
            Bind<IGameWorldFactory>().To<GameWorldFactory>().InSingletonScope();
            Bind<IObjectFactory<CollectibleItem>>().To<ObjectFactory<CollectibleItem>>().InSingletonScope();
            Bind<IObjectFactory<Ghost>>().To<ObjectFactory<Ghost>>().InSingletonScope();
            Bind<IGameView>().To<ConsoleRenderer>().InSingletonScope();
            Bind<IInputProvider>().To<ConsoleInputProvider>().InSingletonScope();
            Bind<ICollisionService>().To<CollisionService>().InSingletonScope();
            Bind<IAuthService>().To<ConsoleAuthService>().InSingletonScope();
            Bind<ILevelRepository>().ToMethod(ctx =>
            {
                IDapperContextProvider dapper = ctx.Kernel.Get<IDapperContextProvider>();
                return new LevelRepository(dapper, 0);
            }).InSingletonScope();
            Bind<ILevelSelector>().To<ConsoleMenu>().InSingletonScope();    
            Bind<AppPresenter>().ToSelf().InSingletonScope();
        }
    }
}
