namespace Backend.Models
{
    public class User
    {

        public int Id { get; set; }                // Primary key
        public string UserName { get; set; } = ""; // Username
        public string Email { get; set; } = "";    // Email address
        public string PasswordHash { get; set; } = ""; // Hashed password
        public string? PhoneNumber { get; set; } // Phone number
        public user_role Role { get; set; }  // User role (Admin, User, Staff)
        public DateOnly DateOfBirth { get; set; } // Date of birth  
    }
    public enum user_role
    {
        Admin = 1,
        User = 2,
        Staff = 3
    }
}
