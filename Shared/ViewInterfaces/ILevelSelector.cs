using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Shared.ViewInterfaces
{
    public interface ILevelSelector
    {
        /// <summary>
        /// Выбор уровня
        /// </summary>
        /// <returns>Уровень внутри таска</returns>
        Task<LevelDto> SelectLevel(IEnumerable<LevelDto> levels);
        event Action? OnResetProgressRequested;
    }
}
