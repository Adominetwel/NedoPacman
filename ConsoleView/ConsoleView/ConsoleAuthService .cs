using DAL.EntityFramework;
using DAL.Repository;
using DAL.UnitOfWork;
using Model.Model.User;
using Shared.ViewInterfaces;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleView.ConsoleView
{
    public class ConsoleAuthService : IAuthService
    {
        private readonly IRepository<User> _repo;

        public ConsoleAuthService(IRepository<User> repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public Task<UserDto> Authenticate(IEnumerable<UserDto> existingUsers)
        {
            Console.CursorVisible = true;
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("==========================================================");
                Console.WriteLine("                NEDO PACMAN - ВХОД ИГРОКА                 ");
                Console.WriteLine("==========================================================");
                Console.ResetColor();
                var users = existingUsers.ToList();
                Console.WriteLine(" Доступные игровые профили:");
                for (int i = 0; i < users.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. {users[i].Username}");
                }
                Console.WriteLine("\n  0. Создать новый игровой профиль");
                Console.Write("\n Ваш выбор: ");
                string input = Console.ReadLine();
                if (input == "0")
                {
                    Console.Write(" Введите имя нового игрока: ");
                    string? name = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrEmpty(name))
                    {
                        return Task.FromResult(new UserDto { Id = 0, Username = name });
                    }
                }
                else if (int.TryParse(input, out int idx) && idx > 0 && idx <= users.Count)
                {
                    return Task.FromResult(users[idx - 1]);
                }
            }
        }
    }
}
