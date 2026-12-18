using Application1.Services;
using DAL.Repository;
using DAL.UnitOfWork;
using Model.Model.Factories;
using Model.Model.GameLogic;
using Model.Model.User;
using NedoPacmanVuZ.Model.GameLevel;
using NedoPacmanVuZ.Model.MainLogic;
using Shared.DTOs;
using Shared.MVVM;
using System;
using ViewModel.ViewModels;

namespace ViewModel
{
    public class ViewModelManager : ObservableObject, IDisposable
    {
        private readonly IViewModelFactory _vmFactory;
        private Action? _cleanupCurrent;
        private BaseViewModel? _currentViewModel;
        public BaseViewModel CurrentViewModel
        {
            get => _currentViewModel!;
            private set => SetProperty(ref _currentViewModel, value);
        }
        public ViewModelManager(IViewModelFactory vmFactory)
        {
            _vmFactory = vmFactory ?? throw new ArgumentNullException(nameof(vmFactory));
            NavigateToAuth();
        }
        /// <summary>
        /// Заупскает авторизацию
        /// </summary>
        public void NavigateToAuth()
        {
            ReleaseCurrent();
            var authVm = _vmFactory.CreateAuthViewModel();
            authVm.Authenticated += NavigateToLevelSelect;
            _cleanupCurrent = () => authVm.Authenticated -= NavigateToLevelSelect;
            CurrentViewModel = authVm;
        }
        /// <summary>
        /// Запускает выбор уровня
        /// </summary>
        public void NavigateToLevelSelect()
        {
            ReleaseCurrent();
            var levelVm = _vmFactory.CreateLevelSelectViewModel();
            levelVm.LevelSelected += NavigateToGame;
            _cleanupCurrent = () => levelVm.LevelSelected -= NavigateToGame;
            CurrentViewModel = levelVm;
        }
        /// <summary>
        /// Запускает игру
        /// </summary>
        /// <param name="levelDto">Игровой уровень</param>
        public void NavigateToGame(LevelDto levelDto)
        {
            ReleaseCurrent();
            var gameVm = _vmFactory.CreateGameViewModel(levelDto);
            gameVm.ExitToMenuRequested += NavigateToLevelSelect;
            _cleanupCurrent = () =>
            {
                gameVm.ExitToMenuRequested -= NavigateToLevelSelect;
                gameVm.Dispose();
            };
            CurrentViewModel = gameVm;
        }
        private void ReleaseCurrent()
        {
            _cleanupCurrent?.Invoke();
            _cleanupCurrent = null;
        }
        public void Dispose() => ReleaseCurrent();
    }
}
