using Model.Model.Vectors;
using NedoPacmanVuZ.Model.MainLogic;
using Shared.ViewInterfaces;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application1.Services
{
    public class GameEngine
    {
        public GameCore GameCore;
        private InputDirectionDto _pendingDirection = InputDirectionDto.None;
        private bool _pendingShoot;
        public event Action? OnTickCompleted;
        public event Action<bool>? OnGameOverReached;
        public GameEngine(GameCore gameCore)
        {
            GameCore = gameCore ?? throw new ArgumentNullException(nameof(gameCore));
        }
        /// <summary>
        /// Сохраняет направление движения до следующего игрового тика
        /// </summary>
        /// <param name="direction">Направление движения</param>
        public void SetDirection(InputDirectionDto direction)
        {
            if (direction.X != 0 || direction.Y != 0)
            {
                _pendingDirection = direction;
            }
        }
        /// <summary>
        /// Ставит выстрел в очередь на следующий игровой тик
        /// </summary>
        public void QueueShoot() => _pendingShoot = true;
        /// <summary>
        /// Выполняет один шаг игры
        /// </summary>
        public void Tick()
        {
            if (GameCore.IsGameOver) return;
            var dir = new Vector2(_pendingDirection.X, _pendingDirection.Y);
            bool shoot = _pendingShoot;
            _pendingDirection = InputDirectionDto.None;
            _pendingShoot = false;
            GameCore.Update(dir, shoot);
            OnTickCompleted?.Invoke();
            if (GameCore.IsGameOver)
                OnGameOverReached?.Invoke(GameCore.IsWin);
        }
    }
}
