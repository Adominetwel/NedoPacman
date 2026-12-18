using Shared.MVVM;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class UserDto : ObservableObject
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        private string _username = string.Empty;
        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }
    }
}
