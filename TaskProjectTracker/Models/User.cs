namespace TaskProjectTracker.Models
{
    public class User : Person
    {
        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public User()
        {
        }

        public User(int id, string name, string email, string role)
        {
            Id = id;
            Name = name;
            Email = email;
            Role = role;
        }

        public override string GetRoleDescription()
        {
            return $"User: {Name}, Role: {Role}";
        }
    }
}