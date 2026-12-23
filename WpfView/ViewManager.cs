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
        private readonly Dictionary<Type, Func<BaseView>> _viewMap;
        private BaseView? _currentView;
        public BaseView? CurrentView
        {
            get => _currentView;
            private set => SetProperty(ref _currentView, value);
        }
        public ViewManager(ViewModelManager vmManager)
        {
            _vmManager = vmManager ?? throw new ArgumentNullException(nameof(vmManager));
            _viewMap = new Dictionary<Type, Func<BaseView>>
            {
                [typeof(AuthViewModel)] = () => new AuthView(),
                [typeof(LevelSelectViewModel)] = () => new LevelSelectView(),
                [typeof(GameViewModel)] = () => new GameView()
            };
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
            Type vmType = viewModel.GetType();
            if (!_viewMap.TryGetValue(vmType, out Func<BaseView>? createView))
            {
                throw new InvalidOperationException($"View для {vmType.Name} не зарегистрирована в ViewManager.");
            }
            BaseView view = createView();
            view.DataContext = viewModel;
            CurrentView = view;
            view.Loaded += (_, _) =>
            {
                view.Focus();
                Keyboard.Focus(view);
            };
        }

        public void Dispose()
        {
            _vmManager.PropertyChanged -= OnViewModelChanged;
        }
    }
}
