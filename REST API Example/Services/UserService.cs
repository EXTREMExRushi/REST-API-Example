using REST_API_Example.Data;
using REST_API_Example.Model;
using System.Collections.Generic;
using System.Linq;

namespace REST_API_Example.Services
{


    public class UserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public User GetById(int id)
        {
            return _context.Users.Find(id);
        }

        public User Create(User user)
        {
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            //verify password
            //BCrypt.Net.BCrypt.Verify(inputPassword, storedHash)
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        public bool Update(int id, User updatedUser)
        {
            var user = _context.Users.Find(id);
            if (user == null) return false;

            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            user.Phone = updatedUser.Phone;
            user.Age = updatedUser.Age;
            user.Country = updatedUser.Country;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            _context.SaveChanges();
            return true;
        }
    }

}
