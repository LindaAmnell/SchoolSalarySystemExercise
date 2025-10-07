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

        public override int CalculateSalary()
        {
            int salary = BaseSalary;

            if (IsSenior())
            {
                salary += 500;
            }
            return salary;
        }
    }
}
