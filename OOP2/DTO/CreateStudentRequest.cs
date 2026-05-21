namespace OOP2.DTO
{
    // DTO для создания студента
    public class CreateStudentRequest
    {
        public string Surname { get; set; } = "";
        public string Name { get; set; } = "";
        public string Lastname { get; set; } = "";
        public int Year { get; set; }
        public int Course { get; set; }
        public int Grade { get; set; }
        public int Studno { get; set; }
    }
}