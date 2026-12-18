

using Shared.ViewInterfaces;
using Shared.DTOs;

namespace NedoPacmanVuZ.View.ConsoleView
{
    public class ConsoleInputProvider : IInputProvider
    {
        private bool _shootPressed;

        public InputDirectionDto GetNextDirection()
        {
            InputDirectionDto lastValidDir = InputDirectionDto.None;
            _shootPressed = false;

            while (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.F)
                {
                    _shootPressed = true;
                    continue;
                }

                var dir = key switch
                {
                    ConsoleKey.W => InputDirectionDto.Up,
                    ConsoleKey.S => InputDirectionDto.Down,
                    ConsoleKey.A => InputDirectionDto.Left,
                    ConsoleKey.D => InputDirectionDto.Right,
                    _ => InputDirectionDto.None
                };

                if (dir.X != 0 || dir.Y != 0)
                {
                    lastValidDir = dir;
                }
            }
            return lastValidDir;
        }
        public bool IsShootPressed() => _shootPressed;
    }
}
