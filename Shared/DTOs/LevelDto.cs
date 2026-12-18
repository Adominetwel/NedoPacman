using Shared.MVVM;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class LevelDto : ObservableObject
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }
        private string _modeName = string.Empty;
        public string ModeName
        {
            get => _modeName;
            set => SetProperty(ref _modeName, value);
        }
        private bool _isPassed;
        public bool IsPassed
        {
            get => _isPassed;
            set => SetProperty(ref _isPassed, value);
        }
    }
}
