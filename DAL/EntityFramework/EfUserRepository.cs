using DAL.Repository;
using Model;
using Model.Model.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DAL.EntityFramework
{
    public class EfUserRepository : IRepository<User>
    {
        private readonly IEfContextProvider _contextProvider;

        public EfUserRepository(IEfContextProvider contextProvider)
        {
            _contextProvider = contextProvider ?? throw new ArgumentNullException(nameof(contextProvider));
        }
        public void Create(User obj)
        {
            _contextProvider.Context.Users.Add(obj);
        }
        public IEnumerable<User> ReadAll()
        {
            return _contextProvider.Context.Users.ToList();
        }
        public User ReadById(int id)
        {
            return _contextProvider.Context.Users.FirstOrDefault(u => u.Id == id);
        }
        public void Update(User obj)
        {
            _contextProvider.Context.Users.Update(obj);
        }
        public void Delete(User obj)
        {
            _contextProvider.Context.Users.Remove(obj);
        }
    }
}
