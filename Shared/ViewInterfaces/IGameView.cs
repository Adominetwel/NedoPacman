using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Shared.ViewInterfaces
{
    public interface IGameView
    {
        /// <summary>
        /// Отрисовывает игровую карту
        /// </summary>
        /// <param name="model">Ссылка на модель</param>
        void Render(GameStateDto state);
        /// <summary>
        /// Отрисовывает экран окончания игры
        /// </summary>
        /// <param name="isWin"></param>
        void ShowGameOver(bool isWin);
        /// <summary>
        /// Выход из игры в меню выбора уровней
        /// </summary>
        void Close();
    }
}
