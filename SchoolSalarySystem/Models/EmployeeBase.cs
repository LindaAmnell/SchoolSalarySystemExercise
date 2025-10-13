namespace SchoolSalarySystem.Models
{
    public abstract class EmployeeBase
    {
        public string Name { get; private set; }
        protected double BaseSalary { get; private set; }
        public int YearsWorked { get; set; }
        public bool IsSenior()
        {
            return YearsWorked >= 5;
        }

        public abstract string Role { get; }

        public EmployeeBase(string name, double salary, int years)
        {
            Name = name;
            SetBaseSalary(salary);
            YearsWorked = years;
        }

        public double GetSalary()
        {
            return BaseSalary;
        }

        public abstract double CalculateSalary();
        public double SetBaseSalary(double newSalary)
        {
            if (newSalary < 0)
            {
                Console.WriteLine("Invalid salary. Setting salary to 0.");
                newSalary = 0;
            }

            BaseSalary = newSalary;
            return BaseSalary;
        }

        public override string ToString()
        {
            return $"Name: {Name}, Salary: {BaseSalary}, Yers workt: {YearsWorked}";
        }



    }
}
