using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class GameStateDto
    {
        public int Score { get; set; }
        public int AmmoCount { get; set; }
        public bool IsShootingAllowed { get; set; }
        public string GhostMode { get; set; } = string.Empty;
        public int FrightenedTicksLeft { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public IReadOnlyList<EntityDto> Entities { get; set; } = new List<EntityDto>();
    }
}
