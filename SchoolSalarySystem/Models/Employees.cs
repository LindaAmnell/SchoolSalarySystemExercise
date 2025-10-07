namespace SchoolSalarySystem.Models
{
    public class Employees : EmployeeBase
    {
        public Employees(string name, int salary, int years) : base(name, salary, years)
        {

        }

        public override string Role => "Employee";

        public override int CalculateSalary()
        {
            int salary = BaseSalary;

            if (IsSenior())
            {
                salary += 2000;
            }
            return salary;
        }

    }
}
