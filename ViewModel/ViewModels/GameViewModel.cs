using Application1.Services;
using DAL.Repository;
using DAL.UnitOfWork;
using NedoPacmanVuZ.Model.Entities;
using NedoPacmanVuZ.Model.GameLevel;
using NedoPacmanVuZ.Model.MainLogic;
using Shared.DTOs;
using Shared.MVVM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;

namespace ViewModel.ViewModels
{
    public class GameViewModel : BaseViewModel, IDisposable
    {
        public override string ViewKey => nameof(GameViewModel);
        private readonly GameEngine _engine;
        private readonly Level _level;
        private readonly LevelDto _levelDto;
        private readonly ILevelRepository _levelRepo;
        private readonly IUnitOfWork _uow;
        private CancellationTokenSource? _loopCts;
        public event Action? ExitToMenuRequested;
        public GameStateDto State { get; } = new();
        public RelayCommand MoveUpCommand { get; }
        public RelayCommand MoveDownCommand { get; }
        public RelayCommand MoveLeftCommand { get; }
        public RelayCommand MoveRightCommand { get; }
        private bool _isGameOver;
        public bool IsGameOver
        {
            get => _isGameOver;
            private set => SetProperty(ref _isGameOver, value);
        }
        private bool _isWin;
        public bool IsWin
        {
            get => _isWin;
            private set => SetProperty(ref _isWin, value);
        }
        public RelayCommand<InputDirectionDto> MoveCommand { get; }
        public RelayCommand ShootCommand { get; }
        public RelayCommand ReturnToMenuCommand { get; }
        public GameViewModel(GameEngine engine, Level level, LevelDto levelDto, ILevelRepository levelRepo, IUnitOfWork uow, bool autoStartLoop = true, int tickIntervalMs = 150)
        {
            _engine = engine ?? throw new ArgumentNullException(nameof(engine));
            _level = level ?? throw new ArgumentNullException(nameof(level));
            _levelDto = levelDto ?? throw new ArgumentNullException(nameof(levelDto));
            _levelRepo = levelRepo ?? throw new ArgumentNullException(nameof(levelRepo));
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            MoveCommand = new RelayCommand<InputDirectionDto>(dir => _engine.SetDirection(dir));
            ShootCommand = new RelayCommand(() => _engine.QueueShoot());
            ReturnToMenuCommand = new RelayCommand(() => ExitToMenuRequested?.Invoke());
            _engine.OnTickCompleted += SyncState;
            _engine.OnGameOverReached += HandleGameOver;
            SyncState();
            if (autoStartLoop)
            {
                StartLoop(tickIntervalMs);
            }
            MoveUpCommand = new RelayCommand(() => _engine.SetDirection(InputDirectionDto.Up));
            MoveDownCommand = new RelayCommand(() => _engine.SetDirection(InputDirectionDto.Down));
            MoveLeftCommand = new RelayCommand(() => _engine.SetDirection(InputDirectionDto.Left));
            MoveRightCommand = new RelayCommand(() => _engine.SetDirection(InputDirectionDto.Right));
        }
        //public void ManualTick() => _engine.Tick();
        private async void StartLoop(int intervalMs)
        {
            _loopCts = new CancellationTokenSource();
            try
            {
                while (!_loopCts.Token.IsCancellationRequested && !IsGameOver)
                {
                    await Task.Delay(intervalMs, _loopCts.Token);
                    if (!_loopCts.Token.IsCancellationRequested && !IsGameOver)
                    {
                        _engine.Tick();
                    }
                }
            }
            catch (TaskCanceledException) { }
        }
        private void SyncState()
        {
            GameCore core = _engine.GameCore;
            State.Score = core.Score;
            State.AmmoCount = core.AmmoCount;
            State.IsShootingAllowed = core.GameMode.IsShootingAllowed;
            State.GhostMode = core.CurrentGhostMode.ToString();
            State.FrightenedTicksLeft = core.FrightenedTicksLeft;
            State.Width = core.World.Width;
            State.Height = core.World.Height;
            var entities = new BindingList<EntityDto>();
            foreach (var e in core.World.Entities)
            {
                entities.Add(new EntityDto
                {
                    X = e.Position.X,
                    Y = e.Position.Y,
                    TypeId = e.TypeId,
                    IsInCage = e is Ghost g && g.State == GhostState.InCage
                });
            }
            State.Entities = entities;
        }
        private void HandleGameOver(bool isWin)
        {
            IsWin = isWin;
            IsGameOver = true;
            _loopCts?.Cancel();
            if (isWin)
            {
                _levelDto.IsPassed = true;
                _level.IsPassed = _levelDto.IsPassed;
                _levelRepo.Update(_level);
                _uow.Commit();
            }
        }
        public void Dispose()
        {
            _loopCts?.Cancel();
            _loopCts?.Dispose();
            _engine.OnTickCompleted -= SyncState;
            _engine.OnGameOverReached -= HandleGameOver;
        }
    }
}