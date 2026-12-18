using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class EntityDto
    {
        public int X { get; set; }
        public int Y { get; set; }
        public string TypeId { get; set; } = string.Empty;
        public bool IsInCage { get; set; }
    }
}
