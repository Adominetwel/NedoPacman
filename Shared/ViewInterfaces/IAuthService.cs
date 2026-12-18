using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Shared.ViewInterfaces
{
    public interface IAuthService
    {
        /// <summary>
        /// Авторизует пользователя
        /// </summary>
        /// <returns>Ссылка на объект пользователя (обёрнуто в таск)</returns>
        Task<UserDto> Authenticate(IEnumerable<UserDto> existingUsers);
    }
}
