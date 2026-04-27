using Practical_15.Models.Entities;

namespace Practical_15.Models.Interfaces
{
    public interface IUserRepository
    {
        User GetUser(string username, string password);
        void AddUser(User u);
    }
}
