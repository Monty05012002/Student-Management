namespace StudentManagement.DTOs
{
    public class FacultyDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
    }

    public class CreateFacultyDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UpdateFacultyDto
    {
        public string FullName { get; set; }
    }
}
