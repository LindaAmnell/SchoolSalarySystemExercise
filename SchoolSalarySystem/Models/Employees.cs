using SchoolSalarySystem.Services;

namespace SchoolSalarySystem.Models
{
    public class Employees : EmployeeBase
    {
        public Employees(string name, double salary, int years) : base(name, salary, years)
        {

        }

        public override string Role => "Employee";

        public override double CalculateSalary()
        {

            if (IsSenior())
            {
                double newSalary = SalaryCalculator.AddingBonuses(BaseSalary, 1000);
                return SetBaseSalary(newSalary);
            }
            return BaseSalary;
        }

    }
}
