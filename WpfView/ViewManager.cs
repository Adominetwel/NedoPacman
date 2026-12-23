using Shared.MVVM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using ViewModel;
using ViewModel.ViewModels;
using WpfView.Views;

namespace WpfView
{
    public class ViewManager : ObservableObject, IDisposable
    {
        private readonly ViewModelManager _vmManager;
        private readonly Dictionary<string, Func<BaseView>> _viewMap = new()
        {
            [nameof(AuthViewModel)] = () => new AuthView(),
            [nameof(LevelSelectViewModel)] = () => new LevelSelectView(),
            [nameof(GameViewModel)] = () => new GameView()
        };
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
            if (!_viewMap.TryGetValue(viewModel.ViewKey, out var createView))
                throw new InvalidOperationException($"View не найдена для ключа {viewModel.ViewKey}");

            BaseView view = createView();
            view.DataContext = viewModel;
            CurrentView = view;
        }

        public void Dispose()
        {
            _vmManager.PropertyChanged -= OnViewModelChanged;
        }
    }
}
