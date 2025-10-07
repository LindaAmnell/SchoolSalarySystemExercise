namespace SchoolSalarySystem.Models
{
    public abstract class EmployeeBase
    {

        public string Name { get; private set; }

        protected int BaseSalary { get; private set; }
        public int YearsWorked { get; set; }
        public bool IsSenior()
        {
            return YearsWorked >= 5;
        }

        public abstract string Role { get; }

        public EmployeeBase(string name, int salary, int years)
        {
            Name = name;
            SetBaseSalary(salary);
            YearsWorked = years;
        }

        public abstract int CalculateSalary();
        public void SetBaseSalary(int newSalary)
        {
            if (newSalary < 0)
            {
                Console.WriteLine("Invalid salary. Setting salary to 0.");
                BaseSalary = 0;
            }
            else
            {
                BaseSalary = newSalary;
            }
        }

        public override string ToString()
        {
            return $"Name: {Name}, Salary: {BaseSalary}, Yers workt: {YearsWorked} Role: {Role} ";
        }



    }
}
