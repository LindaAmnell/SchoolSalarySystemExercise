using SchoolSalarySystem.Services;

namespace SchoolSalarySystem.Models
{
    public class Administrator : EmployeeBase
    {
        public string Department { get; set; }

        public Administrator(string name, double salary, int years, string department) : base(name, salary, years)
        {
            Department = department;
        }
        public override string Role => "Administrator";
        public override double CalculateSalary()
        {

            if (IsSenior())
            {
                double newSalary = SalaryCalculator.AddingBonuses(BaseSalary, 3000);
                return SetBaseSalary(newSalary);
            }
            return BaseSalary;
        }

        public override string ToString()
        {
            return base.ToString() + $" Role: {Role}, Department: {Department} ";
        }
    }
}
