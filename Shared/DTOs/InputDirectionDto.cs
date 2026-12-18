using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public readonly struct InputDirectionDto
    {
        public int X { get; }
        public int Y { get; }
        public InputDirectionDto(int x, int y)
        {
            X = x;
            Y = y;
        }
        public static InputDirectionDto None => new(0, 0);
        public static InputDirectionDto Up => new(0, -1);
        public static InputDirectionDto Down => new(0, 1);
        public static InputDirectionDto Left => new(-1, 0);
        public static InputDirectionDto Right => new(1, 0);
    }

}
