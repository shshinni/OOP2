namespace OOP2.Models
{
    public class Teacher : Person
    {
        public int Experience { get; set; }
        public string Status { get; set; } = "assistant";

        public Teacher() : base()
        {
            Experience = 0;
            Status = "assistant";
        }

        public Teacher(string surname, string name, string lastname, int year, int experience, string status)
            : base(surname, name, lastname, year)
        {
            Experience = experience;
            Status = status;
        }

        public void Set(string surname, string name, string lastname, int year, int experience, string status)
        {
            base.Set(surname, name, lastname, year);
            Experience = experience;
            Status = status;
        }

        public override double Salary()
        {
            const int mrot = 20000;
            double result = 0;

            if (Experience > 20)
                result = mrot * 5;
            else if (Experience > 10)
                result = mrot * 4;
            else if (Experience > 5)
                result = mrot * 3;
            else
                result = mrot * 2;

            if (Status == "professor")
                result += 15000;
            else if (Status == "docent")
                result += 5000;
            else if (Status == "assistant")
                result += 2500;

            return result;
        }

        public override string PrintRole()
        {
            return "Преподаватель";
        }

        public string ShowStatus()
        {
            return $"Должность: {Status}";
        }

        public string Promote()
        {
            if (Status == "assistant")
            {
                Status = "docent";
                return $"Преподаватель {Surname} {Name} повышен до доцента!";
            }
            else if (Status == "docent")
            {
                Status = "professor";
                return $"Преподаватель {Surname} {Name} повышен до профессора!";
            }
            else
            {
                return $"Преподаватель {Surname} уже имеет высшую должность";
            }
        }

        public string AddYearOfExperience()
        {
            Experience++;
            string result = $"Преподаватель {Surname} отработал еще год. Стаж: {Experience} лет";

            if (Experience >= 10 && Status == "assistant")
            {
                result += $"\n  Поздравляем! По стажу положено повышение!\n{Promote()}";
            }
            else if (Experience >= 20 && Status == "docent")
            {
                result += $"\n  Поздравляем! По стажу положено повышение!\n{Promote()}";
            }

            return result;
        }
    }
}