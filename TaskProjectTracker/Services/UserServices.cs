using System;
using System.Collections.Generic;
using System.Linq;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Services
{
    public class UserService
    {
        private readonly IUserRepository _repository;
        private readonly Logger _logger;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
            _logger = new Logger();
        }

        private void ValidateUser(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (user.Id <= 0)
                throw new ArgumentException("User ID must be positive.");

            if (string.IsNullOrWhiteSpace(user.Name))
                throw new ArgumentException("User name cannot be empty.");

            if (string.IsNullOrWhiteSpace(user.Email))
                throw new ArgumentException("Email cannot be empty.");

            if (!user.Email.Contains("@") || !user.Email.Contains("."))
                throw new ArgumentException("Please enter a valid email address.");

            if (string.IsNullOrWhiteSpace(user.Role))
                throw new ArgumentException("User role cannot be empty.");
        }

        public void AddUser(User user)
        {
            ValidateUser(user);

            if (_repository.GetUserById(user.Id) != null)
                throw new InvalidOperationException("User ID already exists.");

            _repository.AddUser(user);
            _logger.Log($"User {user.Id} added.");
        }

        public List<User> GetAllUsers()
        {
            return _repository.GetAllUsers();
        }

        public User GetUserById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("User ID must be positive.");

            return _repository.GetUserById(id)
                ?? throw new KeyNotFoundException("User not found.");
        }

        public void UpdateUser(User user)
        {
            ValidateUser(user);
            GetUserById(user.Id);

            _repository.UpdateUser(user);
            _logger.Log($"User {user.Id} updated.");
        }

        public void DeleteUser(int id)
        {
            GetUserById(id);

            _repository.DeleteUser(id);
            _logger.Log($"User {id} deleted.");
        }
    }
}
