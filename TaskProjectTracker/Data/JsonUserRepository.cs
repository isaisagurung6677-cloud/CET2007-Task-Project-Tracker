using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Data
{
    public class JsonUserRepository : IUserRepository
    {
        private readonly string _filePath;
        private List<User> _users;

        public JsonUserRepository()
        {
            _filePath = "users.json";
            _users = LoadUsers();
        }

        private List<User> LoadUsers()
        {
            if (!File.Exists(_filePath))
            {
                return new List<User>();
            }

            string json = File.ReadAllText(_filePath);

            return JsonSerializer.Deserialize<List<User>>(json)
                   ?? new List<User>();
        }

        public void SaveUsers()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(_users, options);
            File.WriteAllText(_filePath, json);
        }

        public void AddUser(User user)
        {
            _users.Add(user);
            SaveUsers();
        }

        public List<User> GetAllUsers()
        {
            return _users;
        }

        public User? GetUserById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public void UpdateUser(User user)
        {
            User? existingUser = GetUserById(user.Id);

            if (existingUser != null)
            {
                int index = _users.IndexOf(existingUser);
                _users[index] = user;
                SaveUsers();
            }
        }

        public void DeleteUser(int id)
        {
            User? user = GetUserById(id);

            if (user != null)
            {
                _users.Remove(user);
                SaveUsers();
            }
        }
    }
}