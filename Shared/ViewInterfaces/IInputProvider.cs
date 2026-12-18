using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Shared.ViewInterfaces
{
    public interface IInputProvider
    {
        /// <summary>
        /// Создаёт вектор направления движения
        /// </summary>
        /// <returns>вектор направления движения</returns>
        InputDirectionDto GetNextDirection();
        /// <summary>
        /// Проверяет, выполнил ли игрок выстрел на данном ходу
        /// </summary>
        /// <returns>true если выстрелил, иначе false</returns>
        bool IsShootPressed();
    }
}
