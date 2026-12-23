using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Shared.MVVM
{
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute() => _canExecute?.Invoke() ?? true;
        public void Execute() => _execute();
        bool ICommand.CanExecute(object? parameter) => CanExecute();
        void ICommand.Execute(object? parameter) => Execute();
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool>? _canExecute;
        public RelayCommand(Action<T> execute, Func<T, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(T parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(T parameter) => _execute(parameter);
        bool ICommand.CanExecute(object? parameter) => parameter is T typed && CanExecute(typed);
        void ICommand.Execute(object? parameter)
        {
            if (parameter is T typed)
                Execute(typed);
        }
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
