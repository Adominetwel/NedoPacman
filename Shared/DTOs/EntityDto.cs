using Shared.MVVM;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class EntityDto : ObservableObject
    {
        private int _x;
        public int X
        {
            get => _x;
            set => SetProperty(ref _x, value);
        }

        private int _y;
        public int Y
        {
            get => _y;
            set => SetProperty(ref _y, value);
        }

        private string _typeId = string.Empty;
        public string TypeId
        {
            get => _typeId;
            set => SetProperty(ref _typeId, value);
        }

        private bool _isInCage;
        public bool IsInCage
        {
            get => _isInCage;
            set => SetProperty(ref _isInCage, value);
        }
    }
}
