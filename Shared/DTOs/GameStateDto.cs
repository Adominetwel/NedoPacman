using Shared.MVVM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Shared.DTOs
{
    public class GameStateDto : ObservableObject
    {
        private int _score;
        public int Score
        {
            get => _score;
            set => SetProperty(ref _score, value);
        }
        private int _ammoCount;
        public int AmmoCount
        {
            get => _ammoCount;
            set => SetProperty(ref _ammoCount, value);
        }
        private bool _isShootingAllowed;
        public bool IsShootingAllowed
        {
            get => _isShootingAllowed;
            set => SetProperty(ref _isShootingAllowed, value);
        }
        private string _ghostMode = string.Empty;
        public string GhostMode
        {
            get => _ghostMode;
            set => SetProperty(ref _ghostMode, value);
        }
        private int _frightenedTicksLeft;
        public int FrightenedTicksLeft
        {
            get => _frightenedTicksLeft;
            set => SetProperty(ref _frightenedTicksLeft, value);
        }
        private int _width;
        public int Width
        {
            get => _width;
            set => SetProperty(ref _width, value);
        }
        private int _height;
        public int Height
        {
            get => _height;
            set => SetProperty(ref _height, value);
        }
        private BindingList<EntityDto> _entities = new();
        public BindingList<EntityDto> Entities
        {
            get => _entities;
            set => SetProperty(ref _entities, value);
        }
    }
}
