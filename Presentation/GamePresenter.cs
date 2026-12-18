using Application1.Services;
using Shared.ViewInterfaces;
using NedoPacmanVuZ.Model.Entities;
using NedoPacmanVuZ.Model.MainLogic;
using NedoPacmanVuZ.View;
using Shared.DTOs;

namespace Presentation
{
    public class GamePresenter
    {
        private readonly GameEngine _engine;
        private readonly IGameView _view;
        private TaskCompletionSource<bool>? _sessionTaskSource;
        private bool _isSessionActive;

        public GamePresenter(GameEngine engine, IGameView view)
        {
            _engine = engine ?? throw new ArgumentNullException(nameof(engine));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            _engine.OnTickCompleted += HandleTickCompleted;
            _engine.OnGameOverReached += HandleGameOverReached;
        }
        /// <summary>
        /// Запуск сессии
        /// </summary>
        /// <param name="speedMs">Задержка в мс</param>
        /// <returns>реузльтат операции обёрнутый в таск</returns>
        public Task<bool> RunSessionAsync(int speedMs)
        {
            _sessionTaskSource = new TaskCompletionSource<bool>();
            _isSessionActive = true;

            _view.Render(MapToDto(_engine.GameCore));
            StartTickerLoop(speedMs);

            return _sessionTaskSource.Task;
        }
        private async void StartTickerLoop(int intervalMs)
        {
            while (_isSessionActive && !_engine.GameCore.IsGameOver)
            {
                _engine.Tick();

                if (!_engine.GameCore.IsGameOver)
                {
                    await Task.Delay(intervalMs);
                }
            }
        }
        private void HandleTickCompleted()
        {
            _view.Render(MapToDto(_engine.GameCore));
        }
        private void HandleGameOverReached(bool isWin)
        {
            _isSessionActive = false;
            _engine.OnTickCompleted -= HandleTickCompleted;
            _engine.OnGameOverReached -= HandleGameOverReached;

            _view.ShowGameOver(isWin);
            _sessionTaskSource?.TrySetResult(isWin);
        }
        private static GameStateDto MapToDto(GameCore core)
        {
            var entities = core.World.Entities.Select(e => new EntityDto
            {
                X = e.Position.X,
                Y = e.Position.Y,
                TypeId = e.TypeId,
                IsInCage = e is Ghost g && g.State == GhostState.InCage
            }).ToList();

            return new GameStateDto
            {
                Score = core.Score,
                AmmoCount = core.AmmoCount,
                IsShootingAllowed = core.GameMode.IsShootingAllowed,
                GhostMode = core.CurrentGhostMode.ToString(),
                FrightenedTicksLeft = core.FrightenedTicksLeft,
                Width = core.World.Width,
                Height = core.World.Height,
                Entities = entities
            };
        }
    }
}
