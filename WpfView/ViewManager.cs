using Shared.MVVM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using ViewModel;
using ViewModel.ViewModels;
using WpfView.Views;

namespace WpfView
{
    public class ViewManager : ObservableObject, IDisposable
    {
        private readonly ViewModelManager _vmManager;
        private BaseView? _currentView;
        public BaseView? CurrentView
        {
            get => _currentView;
            private set => SetProperty(ref _currentView, value);
        }
        public ViewManager(ViewModelManager vmManager)
        {
            _vmManager = vmManager ?? throw new ArgumentNullException(nameof(vmManager));
            _vmManager.PropertyChanged += OnViewModelChanged;
            UpdateView(_vmManager.CurrentViewModel);
        }

        private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ViewModelManager.CurrentViewModel))
            {
                UpdateView(_vmManager.CurrentViewModel);
            }
        }

        private void UpdateView(BaseViewModel viewModel)
        {
            BaseView view = viewModel switch
            {
                AuthViewModel => new AuthView(),
                LevelSelectViewModel => new LevelSelectView(),
                GameViewModel => new GameView(),
                _ => throw new InvalidOperationException($"Неизвестная ViewModel: {viewModel.GetType().Name}")
            };

            view.DataContext = viewModel;
            CurrentView = view;
        }
        public void Dispose()
        {
            _vmManager.PropertyChanged -= OnViewModelChanged;
        }
    }
}
