using Practical_15.Models.Data;
using Practical_15.Models.Entities;
using Practical_15.Models.Interfaces;
using System.Linq;

namespace Practical_15.Models.Services
{
    public class UserRepository : IUserRepository
    {
        public User GetUser(string username, string password)
        {
            using(AppDbContext db = new AppDbContext())
            {
                return db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            }
        }

        public void AddUser(User u)
        {
            using (AppDbContext db = new AppDbContext())
            {
                db.Users.Add(u);
                db.SaveChanges();
            }
        }
    }
}