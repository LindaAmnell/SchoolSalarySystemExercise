namespace SchoolSalarySystem.Models
{
    public class Teacher : EmployeeBase
    {

        public string Subject { get; set; }
        public int ClassesPerWeek { get; set; }


        public Teacher(string name, double salary, int years, string subject, int classes) : base(name, salary, years)
        {
            Subject = subject;
            ClassesPerWeek = classes;
        }
        public override string Role => "Teacher";
        public override double CalculateSalary()
        {
            double salary = BaseSalary;

            if (IsSenior())
            {
                salary += 2000;
                SetBaseSalary(salary);
            }

            int bonus = 600;

            double totalBonus = bonus * ClassesPerWeek;

            double newSalary = BaseSalary + totalBonus;

            return SetBaseSalary(newSalary);
        }

        public override string ToString()
        {
            return base.ToString() + $" Role: {Role}, Has the subject: {Subject} | classes per week: {ClassesPerWeek}  ";
        }
    }
}
