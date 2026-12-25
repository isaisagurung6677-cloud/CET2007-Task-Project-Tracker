using System.Collections.Generic;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Interfaces
{
    public interface IUserRepository
    {
        void AddUser(User user);

        List<User> GetAllUsers();

        User? GetUserById(int id);

        void UpdateUser(User user);

        void DeleteUser(int id);

        void SaveUsers();
    }
}