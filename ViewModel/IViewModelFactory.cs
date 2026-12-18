using NedoPacmanVuZ.Model.GameLevel;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using ViewModel.ViewModels;

namespace ViewModel
{
    public interface IViewModelFactory
    {
        /// <summary>
        /// Создаёт ViewModel авторизации
        /// </summary>
        /// <returns>ViewModel авторизации</returns>
        AuthViewModel CreateAuthViewModel();
        /// <summary>
        /// Создаёт ViewModel выбора уровня
        /// </summary>
        /// <returns>ViewModel выбора уровня</returns>
        LevelSelectViewModel CreateLevelSelectViewModel();
        /// <summary>
        /// Создаёт ViewModel игрового уровня
        /// </summary>
        /// <param name="levelDto">ДТО игрового уровня</param>
        /// <returns>ViewModel игрового уровня</returns>
        GameViewModel CreateGameViewModel(LevelDto levelDto);
    }
}
