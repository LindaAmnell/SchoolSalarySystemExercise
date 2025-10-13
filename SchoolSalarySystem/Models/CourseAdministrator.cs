namespace SchoolSalarySystem.Models
{
    public class CourseAdministrator : EmployeeBase
    {
        public int ActiveCourses { get; set; }
        public CourseAdministrator(string name, int salary, int years, int active) : base(name, salary, years)
        {
            ActiveCourses = active;
        }

        public override string Role => "Course Administrator";

        public override double CalculateSalary()
        {
            double salary = BaseSalary;

            if (IsSenior())
            {
                salary += 2000;
                SetBaseSalary(salary);
            }

            int bonus = 500;

            double totalBonus = bonus * ActiveCourses;

            double newSalary = BaseSalary + totalBonus;

            return SetBaseSalary(newSalary);
        }

        public override string ToString()
        {
            return base.ToString() + $" Role: {Role}, active courses {ActiveCourses} ";
        }
    }
}
