using Application1.Services;
using ConsoleView.ConsoleView;
using DAL.Dapper;
using DAL.Repository;
using DAL.UnitOfWork;
using Model.Model.Factories;
using Model.Model.GameLogic;
using Model.Model.User;
using Shared.ViewInterfaces;
using NedoPacmanVuZ.Model.Entities;
using NedoPacmanVuZ.Model.Entities.Collectibles;
using NedoPacmanVuZ.Model.Factories;
using NedoPacmanVuZ.Model.GameLevel;
using NedoPacmanVuZ.Model.MainLogic;
using NedoPacmanVuZ.View;
using Presentation;
using Shared.DTOs;
using System;
using System.Linq;

namespace Presentation
{
    public class AppPresenter
    {
        private readonly IUnitOfWork _uow;
        private readonly IRepository<User> _userRepo;
        private readonly ILevelRepository _levelRepository;
        private readonly IGameView _gameView;
        private readonly IInputProvider _inputProvider;
        private readonly ICollisionService _collisionService;
        private readonly IGameWorldFactory _worldFactory;
        private readonly IAuthService _authService;
        private readonly ILevelSelector _levelSelector;
        private List<Level> _cachedLevels = new();
        public AppPresenter(
             IUnitOfWork uow,
             IRepository<User> userRepo,
             IGameView gameView,
             IInputProvider inputProvider,
             ICollisionService collisionService,
             IObjectFactory<CollectibleItem> itemFactory,
             IObjectFactory<Ghost> ghostFactory,
             IGameWorldFactory worldFactory,
             IAuthService authService,
             ILevelSelector levelSelector,
             ILevelRepository levelRepository)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _userRepo = userRepo ?? throw new ArgumentNullException(nameof(userRepo));
            _gameView = gameView ?? throw new ArgumentNullException(nameof(gameView));
            _inputProvider = inputProvider ?? throw new ArgumentNullException(nameof(inputProvider));
            _collisionService = collisionService ?? throw new ArgumentNullException(nameof(collisionService));
            _worldFactory = worldFactory ?? throw new ArgumentNullException(nameof(worldFactory));
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _levelSelector = levelSelector ?? throw new ArgumentNullException(nameof(levelSelector));
            _levelRepository = levelRepository ?? throw new ArgumentNullException(nameof(levelRepository));
        }

        /// <summary>
        /// Точка запуска приложения
        /// </summary>
        public async void Run()
        {
            try
            {
                await TransitionToAuth();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Какая-то странная ошибка: {ex.Message}");
            }
        }

        private async Task TransitionToAuth()
        {
            var userDtos = _userRepo.ReadAll()
                .Select(u => new UserDto { Id = u.Id, Username = u.Username })
                .ToList();

            UserDto selectedDto = await _authService.Authenticate(userDtos);

            User currentUser;
            if (selectedDto.Id == 0)
            {
                currentUser = new User { Username = selectedDto.Username };
                _userRepo.Create(currentUser);
                _uow.Commit();
            }
            else
            {
                currentUser = _userRepo.ReadById(selectedDto.Id);
            }

            _levelRepository.SetCurrentUserId(currentUser.Id);
            await TransitionToLevelSelection();
        }

        private async Task TransitionToLevelSelection()
        {
            _cachedLevels = _levelRepository.ReadAll().ToList();
            var levelDtos = _cachedLevels.Select(l => new LevelDto
            {
                Id = l.Id,
                Name = l.Name,
                ModeName = l.GameMode.ModeId.Replace("mode.", ""),
                IsPassed = l.IsPassed
            }).ToList();

            LevelDto selectedDto = await _levelSelector.SelectLevel(levelDtos);
            Level selectedLevel = _cachedLevels.First(l => l.Id == selectedDto.Id);

            await StartGameSession(selectedLevel);
        }

        private async Task StartGameSession(Level level)
        {
            Console.Clear();

            GameMap world = _worldFactory.CreateWorld(level.Id);
            var gameCore = new GameCore(world, level.GameMode, _collisionService);

            var gameEngine = new GameEngine(gameCore, _inputProvider);
            var gamePresenter = new GamePresenter(gameEngine, _gameView);

            bool isWin = await gamePresenter.RunSessionAsync(speedMs: 150);

            if (isWin)
            {
                level.IsPassed = true;
                _levelRepository.Update(level);
                _uow.Commit();
            }

            _gameView.Close();
            await TransitionToLevelSelection();
        }

        private void HandleResetProgress()
        {
            _levelRepository.ResetAllProgress();
            _uow.Commit();
        }
    }
}