using Shared.MVVM;
using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModel
{
    public abstract class BaseViewModel : ObservableObject
    {
        public abstract string ViewKey { get; }
    }
}
