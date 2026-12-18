using NedoPacmanVuZ.View.ConsoleView;
using Shared.DTOs;
using System;
using System.ComponentModel;
using System.Threading;
using ViewModel;
using ViewModel.ViewModels;

namespace ConsoleView.ConsoleView
{
    public class ConsoleAppHost
    {
        private readonly ViewModelManager _vmManager;
        private readonly ConsoleRenderer _renderer = new();
        private CancellationTokenSource? _screenCts;
        public ConsoleAppHost(ViewModelManager vmManager)
        {
            _vmManager = vmManager ?? throw new ArgumentNullException(nameof(vmManager));
            _vmManager.PropertyChanged += OnManagerPropertyChanged;
        }
        /// <summary>
        /// Заупскает программу
        /// </summary>
        public void Run()
        {
            HandleViewModelChanged(_vmManager.CurrentViewModel);
        }
        private void OnManagerPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ViewModelManager.CurrentViewModel))
            {
                HandleViewModelChanged(_vmManager.CurrentViewModel);
            }
        }
        private void HandleViewModelChanged(BaseViewModel currentVm)
        {
            _screenCts?.Cancel();
            _screenCts = new CancellationTokenSource();
            var token = _screenCts.Token;
            switch (currentVm)
            {
                case AuthViewModel authVm:
                    RunAuthView(authVm);
                    break;
                case LevelSelectViewModel levelVm:
                    RunLevelSelectView(levelVm);
                    break;
                case GameViewModel gameVm:
                    RunGameView(gameVm, token);
                    break;
            }
        }
        private void RunAuthView(AuthViewModel vm)
        {
            Console.CursorVisible = true;
            while (_vmManager.CurrentViewModel == vm)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("==========================================================");
                Console.WriteLine("                NEDO PACMAN - ВХОД ИГРОКА                 ");
                Console.WriteLine("==========================================================");
                Console.ResetColor();
                Console.WriteLine(" Доступные игровые профили:");
                for (int i = 0; i < vm.Users.Count; i++)
                    Console.WriteLine($"  {i + 1}. {vm.Users[i].Username}");
                Console.WriteLine("\n  0. Создать новый игровой профиль");
                Console.Write("\n Ваш выбор: ");

                string? input = Console.ReadLine();
                if (input == "0")
                {
                    Console.Write(" Введите имя нового игрока: ");
                    vm.NewUsername = Console.ReadLine() ?? string.Empty;
                    if (vm.CreateNewUserCommand.CanExecute(null))
                    {
                        vm.CreateNewUserCommand.Execute(null);
                        break;
                    }
                }
                else if (int.TryParse(input, out int idx) && idx > 0 && idx <= vm.Users.Count)
                {
                    vm.SelectedUser = vm.Users[idx - 1];
                    if (vm.SelectExistingUserCommand.CanExecute(null))
                    {
                        vm.SelectExistingUserCommand.Execute(null);
                        break;
                    }
                }
            }
        }
        private void RunLevelSelectView(LevelSelectViewModel vm)
        {
            int selectedIndex = 0;
            Console.CursorVisible = false;
            while (_vmManager.CurrentViewModel == vm && vm.Levels.Count > 0)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("==========================================================");
                Console.WriteLine("                NEDO PACMAN - ВЫБОР УРОВНЯ               ");
                Console.WriteLine("==========================================================");
                Console.ResetColor();
                Console.WriteLine();
                for (int i = 0; i < vm.Levels.Count; i++)
                {
                    var lvl = vm.Levels[i];
                    string progressStatus = lvl.IsPassed ? "[ПРОЙДЕН]" : "[      ]";

                    if (i == selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"  > {progressStatus} {lvl.Name.PadRight(40)} [Режим: {lvl.ModeName}] ");
                    }
                    else
                    {
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.ForegroundColor = lvl.IsPassed ? ConsoleColor.Green : ConsoleColor.Gray;
                        Console.WriteLine($"    {progressStatus} {lvl.Name.PadRight(40)} [Режим: {lvl.ModeName}] ");
                    }
                }
                Console.ResetColor();
                Console.WriteLine("\n----------------------------------------------------------");
                Console.WriteLine(" Навигация: [W / S] или [Стрелочки]. Выбор: [Enter]. Сброс: [R]");
                Console.WriteLine("----------------------------------------------------------");
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.W || key == ConsoleKey.UpArrow)
                {
                    selectedIndex = (selectedIndex == 0) ? vm.Levels.Count - 1 : selectedIndex - 1;
                }
                else if (key == ConsoleKey.S || key == ConsoleKey.DownArrow)
                {
                    selectedIndex = (selectedIndex == vm.Levels.Count - 1) ? 0 : selectedIndex + 1;
                }
                else if (key == ConsoleKey.R)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n Вы уверены, что хотите сбросить ВЕСЬ прогресс? (Y/N)");
                    Console.ResetColor();
                    if (Console.ReadKey(true).Key == ConsoleKey.Y)
                    {
                        vm.ResetProgressCommand.Execute(null);
                        selectedIndex = 0;
                    }
                }
                else if (key == ConsoleKey.Enter)
                {
                    Console.Clear();
                    vm.SelectedLevel = vm.Levels[selectedIndex];
                    if (vm.StartLevelCommand.CanExecute(null))
                    {
                        vm.StartLevelCommand.Execute(null);
                        break;
                    }
                }
            }
        }
        private void RunGameView(GameViewModel vm, CancellationToken token)
        {
            Console.Clear();
            _renderer.Render(vm.State);
            void OnStatePropertyChanged(object? sender, PropertyChangedEventArgs e)
            {
                if (e.PropertyName == nameof(GameStateDto.Entities) && !vm.IsGameOver)
                {
                    _renderer.Render(vm.State);
                }
            }
            void OnGameVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
            {
                if (e.PropertyName == nameof(GameViewModel.IsGameOver) && vm.IsGameOver)
                {
                    _renderer.ShowGameOver(vm.IsWin);
                }
            }
            vm.State.PropertyChanged += OnStatePropertyChanged;
            vm.PropertyChanged += OnGameVmPropertyChanged;
            new Thread(() =>
            {
                while (!token.IsCancellationRequested && !vm.IsGameOver)
                {
                    if (!Console.KeyAvailable)
                    {
                        Thread.Sleep(15);
                        continue;
                    }
                    var key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.F)
                    {
                        vm.ShootCommand.Execute(null);
                        continue;
                    }
                    var dir = key switch
                    {
                        ConsoleKey.W or ConsoleKey.UpArrow => InputDirectionDto.Up,
                        ConsoleKey.S or ConsoleKey.DownArrow => InputDirectionDto.Down,
                        ConsoleKey.A or ConsoleKey.LeftArrow => InputDirectionDto.Left,
                        ConsoleKey.D or ConsoleKey.RightArrow => InputDirectionDto.Right,
                        _ => InputDirectionDto.None
                    };
                    if (dir.X != 0 || dir.Y != 0)
                    {
                        vm.MoveCommand.Execute(dir);
                    }
                }
                vm.State.PropertyChanged -= OnStatePropertyChanged;
                vm.PropertyChanged -= OnGameVmPropertyChanged;
                if (!token.IsCancellationRequested && vm.IsGameOver)
                {
                    _renderer.Close();
                    vm.ReturnToMenuCommand.Execute(null);
                }
            })
            { IsBackground = true }.Start();
        }
    }
}
