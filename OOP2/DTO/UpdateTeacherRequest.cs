namespace OOP2.DTO
{
    // DTO для обновления учителя - ДОБАВЬТЕ ЭТО!
    public class UpdateTeacherRequest
    {
        public string Surname { get; set; } = "";
        public string Name { get; set; } = "";
        public string Lastname { get; set; } = "";
        public int Year { get; set; }
        public int Experience { get; set; }
        public string Status { get; set; } = "assistant";
    }
}