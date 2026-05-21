namespace OOP2.DTO
{
    // DTO для обновления студента
    public class UpdateStudentRequest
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