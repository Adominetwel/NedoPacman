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
        private readonly GameCore _gameCore;
        private readonly IInputProvider _inputProvider;
        private bool _isRunning;
        public event Action? OnTickCompleted;
        public event Action<bool>? OnGameOverReached;
        public GameCore GameCore => _gameCore;
        public GameEngine(GameCore gameCore, IInputProvider inputProvider)
        {
            _gameCore = gameCore ?? throw new ArgumentNullException(nameof(gameCore));
            _inputProvider = inputProvider ?? throw new ArgumentNullException(nameof(inputProvider));
        }
        /// <summary>
        /// Выполняет один шаг игры
        /// </summary>
        public void Tick()
        {
            if (_gameCore.IsGameOver) return;
            InputDirectionDto dirDto = _inputProvider.GetNextDirection();
            Vector2 currentDir = new Vector2(dirDto.X, dirDto.Y);
            bool shootPressed = _inputProvider.IsShootPressed();
            _gameCore.Update(currentDir, shootPressed);
            OnTickCompleted?.Invoke();
            if (_gameCore.IsGameOver)
                OnGameOverReached?.Invoke(_gameCore.IsWin);
        }
    }
}
