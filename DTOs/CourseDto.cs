namespace StudentManagement.Models.DTO
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
    }

    public class CreateCourseDto
    {
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
    }

    public class UpdateCourseDto
    {
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
    }
}
