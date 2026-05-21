namespace OOP2.Models
{
    public class Student : Person
    {
        public int Grade { get; set; }
        public int Course { get; set; }
        public int Studno { get; set; }

        public Student() : base()
        {
            Grade = 3;
            Course = 1;
            Studno = 0;
        }

        public Student(string surname, string name, string lastname, int year, int course, int grade, int studno)
            : base(surname, name, lastname, year)
        {
            Grade = grade;
            Course = course;
            Studno = studno;
        }

        public void Set(string surname, string name, string lastname, int year, int course, int grade)
        {
            base.Set(surname, name, lastname, year);
            Course = course;
            Grade = grade;
        }

        public override double Salary()
        {
            if (Grade == 5)
                return 5000;
            else if (Grade == 4)
                return 4000;
            else
                return 0;
        }

        public override string PrintRole()
        {
            return "Студент";
        }

        public string GoAcademicLeave()
        {
            Grade = 0;
            return $"Студент {Surname} {Name} ушел в академический отпуск";
        }

        public bool IsOnAcademicLeave()
        {
            return Grade == 0;
        }

        public string NextCourse()
        {
            if (Grade >= 3 && Course < 5)
            {
                Course++;
                return $"Студент {Surname} {Name} переведен на {Course} курс!";
            }
            else if (Grade < 3)
            {
                return Expel();
            }
            else
            {
                return $"Студент {Surname} {Name} уже на {Course} курсе (выпускник)";
            }
        }

        public string Expel()
        {
            Course = 0;
            Grade = 2;
            return $"Студент {Surname} {Name} отчислен :(";
        }

        public string OutStudno(int studno)
        {
            Studno = studno;
            return $"Номер студенческого: {Studno}";
        }
    }
}