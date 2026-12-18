using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ViewModel.ViewModels;

namespace WpfView.Views
{
    public partial class GameView : UserControl
    {
        private const double CellSize = 24.0;
        private GameViewModel? _vm;
        private int _frame;

        public GameView()
        {
            InitializeComponent();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Focus();
            if (DataContext is GameViewModel vm)
            {
                _vm = vm;
                _vm.State.PropertyChanged += OnStatePropertyChanged;
                RenderBoard();
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_vm != null)
            {
                _vm.State.PropertyChanged -= OnStatePropertyChanged;
                _vm = null;
            }
        }

        private void OnStatePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(GameStateDto.Entities))
            {
                Dispatcher.InvokeAsync(RenderBoard);
            }
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (_vm == null || _vm.IsGameOver) return;

            if (e.Key == Key.F || e.Key == Key.Space)
            {
                _vm.ShootCommand.Execute(null);
                return;
            }

            var dir = e.Key switch
            {
                Key.W or Key.Up => InputDirectionDto.Up,
                Key.S or Key.Down => InputDirectionDto.Down,
                Key.A or Key.Left => InputDirectionDto.Left,
                Key.D or Key.Right => InputDirectionDto.Right,
                _ => InputDirectionDto.None
            };

            if (dir.X != 0 || dir.Y != 0)
            {
                _vm.MoveCommand.Execute(dir);
            }
        }

        private void RenderBoard()
        {
            if (_vm == null) return;
            var state = _vm.State;
            _frame++;

            GameCanvas.Width = state.Width * CellSize;
            GameCanvas.Height = state.Height * CellSize;
            GameCanvas.Children.Clear();

            var orderedEntities = state.Entities.OrderBy(e => e.TypeId switch
            {
                "wall" => 1,
                var id when id.StartsWith("dot.") => 2,
                "projectile" => 3,
                var id when id.StartsWith("ghost.") => 4,
                "player" => 5,
                _ => 0
            });

            foreach (var entity in orderedEntities)
            {
                UIElement? shape = CreateEntityShape(entity, state);
                if (shape == null) continue;

                Canvas.SetLeft(shape, entity.X * CellSize);
                Canvas.SetTop(shape, entity.Y * CellSize);
                GameCanvas.Children.Add(shape);
            }
        }

        private UIElement? CreateEntityShape(EntityDto entity, GameStateDto state)
        {
            if (entity.TypeId == "wall")
            {
                return new Rectangle
                {
                    Width = CellSize,
                    Height = CellSize,
                    Fill = new SolidColorBrush(Color.FromRgb(25, 118, 210)),
                    RadiusX = 3,
                    RadiusY = 3
                };
            }

            if (entity.TypeId == "dot.default")
            {
                return new Ellipse
                {
                    Width = 5,
                    Height = 5,
                    Fill = Brushes.LightGray,
                    Margin = new Thickness((CellSize - 5) / 2)
                };
            }

            if (entity.TypeId == "dot.energizer")
            {
                return new Ellipse
                {
                    Width = 12,
                    Height = 12,
                    Fill = Brushes.Orange,
                    Margin = new Thickness((CellSize - 12) / 2)
                };
            }

            if (entity.TypeId == "player")
            {
                return new Ellipse
                {
                    Width = CellSize - 4,
                    Height = CellSize - 4,
                    Fill = Brushes.Yellow,
                    Margin = new Thickness(2)
                };
            }

            if (entity.TypeId == "projectile")
            {
                return new Ellipse
                {
                    Width = 8,
                    Height = 8,
                    Fill = Brushes.Red,
                    Margin = new Thickness((CellSize - 8) / 2)
                };
            }

            if (entity.TypeId.StartsWith("ghost."))
            {
                Brush fill;
                if (entity.IsInCage)
                {
                    fill = Brushes.DimGray;
                }
                else if (state.GhostMode == "Frightened")
                {
                    bool blink = (12 >= state.FrightenedTicksLeft) && (_frame % 2 == 0);
                    fill = blink ? Brushes.White : Brushes.DodgerBlue;
                }
                else
                {
                    fill = entity.TypeId switch
                    {
                        "ghost.blinky" => Brushes.Red,
                        "ghost.pinky" => Brushes.HotPink,
                        "ghost.inky" => Brushes.Cyan,
                        "ghost.clyde" => Brushes.Orange,
                        _ => Brushes.Purple
                    };
                }

                return new Rectangle
                {
                    Width = CellSize - 4,
                    Height = CellSize - 4,
                    Fill = fill,
                    RadiusX = 10,
                    RadiusY = 10,
                    Margin = new Thickness(2)
                };
            }
            return null;
        }
    }
}