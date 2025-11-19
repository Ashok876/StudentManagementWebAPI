namespace StudentManagement.Models
{
    public class UpdateStudentDto
    {
        public required string Name { get; set; }

        public string? Email { get; set; }

        public string? College { get; set; }

        public string? Department { get; set; }
    }
}
