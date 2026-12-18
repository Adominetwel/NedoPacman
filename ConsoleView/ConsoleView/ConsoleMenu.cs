using DAL.Dapper;
using DAL.Repository;
using DAL.UnitOfWork;
using NedoPacmanVuZ.Model;
using Shared.ViewInterfaces;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace NedoPacmanVuZ.View.ConsoleView
{
    public class ConsoleMenu : ILevelSelector
    {
        private int _selectedIndex = 0;
        public event Action? OnResetProgressRequested;
        private readonly ILevelRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        public ConsoleMenu(ILevelRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }
        public Task<LevelDto> SelectLevel(IEnumerable<LevelDto> levels)
        {
            var levelList = levels.ToList();
            Console.CursorVisible = false;

            while (true)
            {
                Console.Clear();
                RenderHeader();

                for (int i = 0; i < levelList.Count; i++)
                {
                    var lvl = levelList[i];
                    string progressStatus = lvl.IsPassed ? "[ПРОЙДЕН]" : "[      ]";

                    if (i == _selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"  > {progressStatus} {lvl.Name.PadRight(40)} [Режим: {lvl.ModeName}] ");
                    }
                    else
                    {
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.ForegroundColor = lvl.IsPassed ? ConsoleColor.Green : ConsoleColor.Gray;
                        Console.WriteLine($"    {progressStatus} {lvl.Name.PadRight(40)} [Режим: {lvl.ModeName}] ");
                    }
                }
                Console.ResetColor();
                RenderFooter();

                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.W || key == ConsoleKey.UpArrow)
                {
                    _selectedIndex = (_selectedIndex == 0) ? levelList.Count - 1 : _selectedIndex - 1;
                }
                else if (key == ConsoleKey.S || key == ConsoleKey.DownArrow)
                {
                    _selectedIndex = (_selectedIndex == levelList.Count - 1) ? 0 : _selectedIndex + 1;
                }
                else if (key == ConsoleKey.R)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n Вы уверены, что хотите сбросить ВЕСЬ прогресс? (Y/N)");
                    Console.ResetColor();
                    if (Console.ReadKey(true).Key == ConsoleKey.Y)
                    {
                        OnResetProgressRequested?.Invoke();
                        foreach (var l in levelList) l.IsPassed = false;
                        _selectedIndex = 0;
                    }
                }
                else if (key == ConsoleKey.Enter)
                {
                    Console.Clear();
                    return Task.FromResult(levelList[_selectedIndex]);
                }
            }
        }
        private void RenderHeader()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("==========================================================");
            Console.WriteLine("                NEDO PACMAN - ВЫБОР УРОВНЯ               ");
            Console.WriteLine("==========================================================");
            Console.ResetColor();
            Console.WriteLine();
        }
        private void RenderFooter()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine(" Навигация: [W / S] или [Стрелочки]. Выбор: [Enter]");
            Console.WriteLine("----------------------------------------------------------");
            Console.ResetColor();
        }
    }
}
