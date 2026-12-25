namespace VedomostOcenok
{
    internal sealed class Student
    {
        public string Surname { get; set; }
        public int Grade { get; set; }

        public Student(string surname, int grade)
        {
            Surname = surname;
            Grade = grade;
        }

        public override string ToString()
        {
            return $"{Surname} — {Grade}";
        }
    }
}
