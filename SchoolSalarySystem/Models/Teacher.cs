namespace SchoolSalarySystem.Models
{
    public class Teacher : EmployeeBase
    {

        public string Subject { get; set; }
        public int ClassesPerWeek { get; set; }


        public Teacher(string name, int salary, int years, string subject, int classes) : base(name, salary, years)
        {
            Subject = subject;
            ClassesPerWeek = classes;
        }
        public override string Role => "Teacher";
        public override int CalculateSalary()
        {

            int salary = BaseSalary;

            if (IsSenior())
            {
                salary += 900;
            }
            return salary;
        }
    }
}
