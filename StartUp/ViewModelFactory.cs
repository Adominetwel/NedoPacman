using Application1.Services;
using DAL.Repository;
using DAL.UnitOfWork;
using Model.Model.Factories;
using Model.Model.GameLogic;
using Model.Model.User;
using NedoPacmanVuZ.Model.GameLevel;
using NedoPacmanVuZ.Model.MainLogic;
using Ninject;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using ViewModel;
using ViewModel.ViewModels;

namespace Startup
{
    public class ViewModelFactory : IViewModelFactory
    {
        private readonly IKernel _kernel;
        public ViewModelFactory(IKernel kernel)
        {
            _kernel = kernel ?? throw new ArgumentNullException(nameof(kernel));
        }
        public AuthViewModel CreateAuthViewModel()
        {
            return new AuthViewModel(
                _kernel.Get<IRepository<User>>(),
                _kernel.Get<ILevelRepository>(),
                _kernel.Get<IUnitOfWork>()
            );
        }
        public LevelSelectViewModel CreateLevelSelectViewModel()
        {
            return new LevelSelectViewModel(
                _kernel.Get<ILevelRepository>(),
                _kernel.Get<IUnitOfWork>()
            );
        }
        public GameViewModel CreateGameViewModel(LevelDto levelDto)
        {
            var levelRepo = _kernel.Get<ILevelRepository>();
            Level level = levelRepo.ReadById(levelDto.Id) ?? throw new InvalidOperationException($"Уровень с ID {levelDto.Id} не найден.");
            var worldFactory = _kernel.Get<IGameWorldFactory>();
            var collisionService = _kernel.Get<ICollisionService>();
            GameMap world = worldFactory.CreateWorld(level.Id);
            var core = new GameCore(world, level.GameMode, collisionService);
            var engine = new GameEngine(core);
            return new GameViewModel(
                engine,
                level,
                levelDto,
                levelRepo,
                _kernel.Get<IUnitOfWork>()
            );
        }
    }
}
