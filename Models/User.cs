namespace StudentManagement.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }  // "Student" or "Faculty"
        public bool IsFirstLogin { get; set; } = true; // forces password change at first login
    }
}
