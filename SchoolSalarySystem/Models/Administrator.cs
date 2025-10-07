namespace SchoolSalarySystem.Models
{
    public class Administrator : EmployeeBase
    {
        public string Department { get; set; }

        public Administrator(string name, int salary, int years, string department) : base(name, salary, years)
        {
            Department = department;
        }
        public override string Role => "Administrator";
        public override int CalculateSalary()
        {
            int salary = BaseSalary;

            if (IsSenior())
            {
                salary += 700;
            }
            return salary;
        }
    }
}
