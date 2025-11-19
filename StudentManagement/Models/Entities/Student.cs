namespace StudentManagement.Models.Entities
{
    public class Student
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public string? Email { get; set; }

        public string? College {  get; set; }

        public string? Department { get; set; }
    }
}
