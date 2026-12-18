using Model.Model.Vectors;
using NedoPacmanVuZ.Model;
using Shared.ViewInterfaces;
using Shared.DTOs;
using System.Runtime.InteropServices;
using System.Text;

namespace NedoPacmanVuZ.View.ConsoleView
{
    public class ConsoleRenderer : IGameView
    {
        private int _animationFrame = 0;

        // null = авто-подбор под окно; можно форсировать (3,2), (2,1) или (1,1)
        private readonly (int bw, int bh)? _forcedScale = (3, 2);
        // 3x2
        private readonly Dictionary<string, (ConsoleColor Color, string Top, string Bottom)> _fullSprites = new()
        {
            { "wall",           (ConsoleColor.Blue,       "███", "███") },
            { "player",         (ConsoleColor.Yellow,     " ☺ ", "   ") },
            { "dot.default",    (ConsoleColor.DarkGray,   " · ", "   ") },
            { "dot.energizer",  (ConsoleColor.DarkGray,   " ◯ ", "   ") },
            { "projectile",     (ConsoleColor.Red,        " Ө ", "   ") },
            { "ghost.blinky",   (ConsoleColor.Red,        " █B", " m ") },
            { "ghost.pinky",    (ConsoleColor.Magenta,    " █P", " m ") },
            { "ghost.inky",     (ConsoleColor.Cyan,       " █I", " m ") },
            { "ghost.clyde",    (ConsoleColor.DarkYellow, " █C", " m ") }
        };

        // 2x1
        private readonly Dictionary<string, (ConsoleColor Color, string Symbol)> _compactSprites = new()
        {
            { "wall",           (ConsoleColor.Blue,       "██") },
            { "player",         (ConsoleColor.Yellow,     "☺ ") },
            { "dot.default",    (ConsoleColor.DarkGray,   "· ") },
            { "dot.energizer",  (ConsoleColor.DarkGray,   "◯ ") },
            { "projectile",     (ConsoleColor.Red,        "Ө ") },
            { "ghost.blinky",   (ConsoleColor.Red,        "B ") },
            { "ghost.pinky",    (ConsoleColor.Magenta,    "P ") },
            { "ghost.inky",     (ConsoleColor.Cyan,       "I ") },
            { "ghost.clyde",    (ConsoleColor.DarkYellow, "C ") }
        };

        // 1x1
        private readonly Dictionary<string, (ConsoleColor Color, string Symbol)> _miniSprites = new()
        {
            { "wall",           (ConsoleColor.Blue,       "█") },
            { "player",         (ConsoleColor.Yellow,     "☺") },
            { "dot.default",    (ConsoleColor.DarkGray,   "·") },
            { "dot.energizer",  (ConsoleColor.DarkGray,   "◯") },
            { "projectile",     (ConsoleColor.Red,        "Ө") },
            { "ghost.blinky",   (ConsoleColor.Red,        "B") },
            { "ghost.pinky",    (ConsoleColor.Magenta,    "P") },
            { "ghost.inky",     (ConsoleColor.Cyan,       "I") },
            { "ghost.clyde",    (ConsoleColor.DarkYellow, "C") }
        };

        public ConsoleRenderer()
        {
            [DllImport("kernel32.dll", SetLastError = true)]
            static extern IntPtr GetConsoleWindow();
            [DllImport("user32.dll", SetLastError = true)]
            static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);
            [DllImport("user32.dll", SetLastError = true)]
            static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
            const uint GW_OWNER = 4;
            const int SW_MAXIMIZE = 3;
            IntPtr hWnd = GetConsoleWindow();
            if (hWnd != IntPtr.Zero)
            {
                IntPtr hTerminalWnd = GetWindow(hWnd, GW_OWNER);
                IntPtr targetWnd = hTerminalWnd != IntPtr.Zero ? hTerminalWnd : hWnd;
                ShowWindow(targetWnd, SW_MAXIMIZE);
            }
            Console.CursorVisible = false;
            Console.OutputEncoding = Encoding.UTF8;
        }

        public void Render(GameStateDto state)
        {
            _animationFrame++;
            Console.SetCursorPosition(0, 0);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"СЧЕТ: {state.Score.ToString().PadRight(8)} | ");
            if (state.IsShootingAllowed)
                Console.Write($"ЗАРЯДЫ: {state.AmmoCount.ToString().PadRight(3)} | ");
            if (state.GhostMode == "Frightened")
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("FRIGHTENED MODE ");
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.Write("[");
                int progress = (int)Math.Ceiling(state.FrightenedTicksLeft / 4.0);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(new string('█', Math.Clamp(progress, 0, 10)));
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(new string('░', Math.Max(0, 10 - progress)));
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.Write("]");
            }
            else if (state.GhostMode == "Scatter")
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("SCATTER MODE ".PadRight(27));
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("CHASE MODE ".PadRight(27));
            }
            Console.WriteLine();
            var (bw, bh) = _forcedScale ?? ChooseScale(state.Width, state.Height);
            Console.ForegroundColor = ConsoleColor.White;
            var (cw, _) = GetConsoleSize();
            int lineWidth = Math.Min(state.Width * bw, cw - 1);
            if (lineWidth > 0)
                Console.WriteLine(new string('─', lineWidth));
            for (int y = 0; y < state.Height; y++)
            {
                for (int subY = 0; subY < bh; subY++)
                {
                    for (int x = 0; x < state.Width; x++)
                    {
                        var entity = GetTopEntityAt(state.Entities, x, y);
                        if (entity == null)
                        {
                            Console.Write(new string(' ', bw));
                            continue;
                        }

                        var (color, text) = GetSprite(entity, subY, state, bw, bh);
                        Console.ForegroundColor = color;
                        Console.Write(text);
                    }
                    Console.WriteLine();
                }
            }
        }

        public void ShowGameOver(bool isWin)
        {
            Console.Clear();
            Console.ForegroundColor = isWin ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine("\n\n");
            if (isWin)
            {
                Console.WriteLine("  ██████╗ ██████╗ ██████╗ ███████╗██████╗  █████╗ ");
                Console.WriteLine("  ██╔══██╗██╔══██╗██╔══██╗██╔════╝██╔══██╗██╔══██╗");
                Console.WriteLine("  ██████╔╝██║  ██║██████╔╝███████╗██║  ██║███████║");
                Console.WriteLine("  ██╔═══╝ ██║  ██║██╔══██╗╚════██║██║  ██║██╔══██║");
                Console.WriteLine("  ██║     ██████╔╝██████╔╝███████║██████╔╝██║  ██║");
                Console.WriteLine("  ╚═╝     ╚═════╝ ╚═════╝ ╚══════╝╚═════╝ ╚═╝  ╚═╝");
            }
            else
            {
                Console.WriteLine("  I G R A    O K O N C H E N A");
            }
            Console.ResetColor();
        }

        public void Close()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n Нажмите любую клавишу для возврата в меню...");
            Console.ResetColor();
            Console.ReadKey(true);
            Console.Clear();
        }
        private static (int w, int h) GetConsoleSize()
        {
            try { return (Console.WindowWidth, Console.WindowHeight); }
            catch { return (80, 25); }
        }

        private static (int bw, int bh) ChooseScale(int width, int height)
        {
            const int headerLines = 2;
            var (cw, ch) = GetConsoleSize();
            int availW = Math.Max(1, cw);
            int availH = Math.Max(1, ch - headerLines);

            if (width * 3 <= availW && height * 2 <= availH) return (3, 2);
            if (width * 2 <= availW && height <= availH) return (2, 1);
            return (1, 1);
        }

        private (ConsoleColor Color, string Text) GetSprite(
            EntityDto entity, int subY, GameStateDto state, int bw, int bh)
        {
            bool fullMode = bw >= 3 && bh >= 2;

            if (entity.TypeId.StartsWith("ghost."))
            {
                if (entity.IsInCage)
                {
                    if (fullMode) return (ConsoleColor.DarkGray, subY == 0 ? " █▓" : " m ");
                    return (ConsoleColor.DarkGray, bw == 2 ? "▓ " : "▓");
                }
                if (state.GhostMode == "Frightened")
                {
                    var c = (state.FrightenedTicksLeft <= 12 && _animationFrame % 2 == 0)
                        ? ConsoleColor.White
                        : ConsoleColor.Blue;
                    if (fullMode) return (c, subY == 0 ? " █F" : " m ");
                    return (c, bw == 2 ? "F " : "F");
                }
            }

            if (fullMode && _fullSprites.TryGetValue(entity.TypeId, out var full))
                return (full.Color, subY == 0 ? full.Top : full.Bottom);

            if (bw == 2 && _compactSprites.TryGetValue(entity.TypeId, out var compact))
                return (compact.Color, compact.Symbol);

            if (_miniSprites.TryGetValue(entity.TypeId, out var mini))
                return (mini.Color, mini.Symbol);

            return (ConsoleColor.White, new string(' ', bw));
        }

        private static EntityDto? GetTopEntityAt(IReadOnlyList<EntityDto> entities, int x, int y)
        {
            EntityDto? best = null;
            int bestPriority = -1;

            foreach (var e in entities)
            {
                if (e.X != x || e.Y != y) continue;

                int priority = e.TypeId switch
                {
                    "player" => 5,
                    var id when id.StartsWith("ghost.") => 4,
                    "projectile" => 3,
                    "wall" => 2,
                    _ => 1
                };

                if (priority > bestPriority)
                {
                    bestPriority = priority;
                    best = e;
                }
            }
            return best;
        }
    }
}