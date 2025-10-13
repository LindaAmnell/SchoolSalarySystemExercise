using SchoolSalarySystem.Models;
using SchoolSalarySystem.Services;
using SchoolSalarySystem.UI;

namespace SchoolSalarySystem
{
    public static class Helper
    {
        public static void AreYouASenior(EmployeeBase e)
        {
            Console.WriteLine($"Hi {e.Name}, let´s see if your a Senior developer!");
            Thread.Sleep(2000);
            if (e.YearsWorked >= 5)
            {
                Console.WriteLine($"Congratulations {e.Name}! You are now a senior developer!");
                Console.WriteLine("Your experience and dedication have paid off. Salary increased accordingly!");
                e.CalculateSalary();
                return;
            }

            Console.WriteLine($"I'm sorry, you have to work {5 - e.YearsWorked} more years, to become a senior.");
        }

        public static void SeeAllEmployees(List<EmployeeBase> employees)
        {
            Console.Clear();

            foreach (EmployeeBase e in employees)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("Press any key to return..");
            Console.ReadKey();
        }


        public static EmployeeBase Add()
        {
            Console.Clear();
            Console.WriteLine("Add new Employee");
            Console.Write("Enter name: ");
            string name = Console.ReadLine();

            Console.Write("Enter a salary: ");
            if (!int.TryParse(Console.ReadLine(), out int salary) || salary < 0)
            {
                Console.WriteLine("Invalid salary, Setting salary to 0");
                salary = 0;
            }

            Console.Write("Enter years worked: ");
            int years = int.Parse(Console.ReadLine());

            EmployeeBase employee = Menu.ChooseRole(name, salary, years);

            return employee;
        }

        public static EmployeeBase SearchEmployee(List<EmployeeBase> employees)
        {
            Console.Clear();
            Console.WriteLine("Search for employee");
            Console.Write("Enter name to seach for: ");
            string name = Console.ReadLine();

            EmployeeBase e = EmployeeService.GetAllEmployes()
                .FirstOrDefault(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (e != null)
            {

                return e;
            }

            Console.WriteLine($"{name} didn't exist ");
            return null;

        }


        public static EmployeeBase ChoseEmploye(List<EmployeeBase> employees)
        {
            string name = Console.ReadLine();

            foreach (EmployeeBase e in employees)
            {
                if (e.Name == name)
                {
                    return e;

                }
            }
            Console.WriteLine("Didn't find the employee");
            return null;
        }

        public static void PayTaxes(List<EmployeeBase> employees)
        {
            foreach (EmployeeBase e in employees)
            {
                Console.WriteLine($"Salary befor: {e.Name} {e.GetSalary()}");
                SalaryCalculator.ApplyingTax(e);
                Console.WriteLine($"Salary after: {e.Name} {e.GetSalary()}\n");

            }
        }

        public static void ShowTotalSalaey(List<EmployeeBase> employees)
        {
            Console.WriteLine($"The total brutto salary for all the employees");
            Console.WriteLine(SalaryCalculator.CalculateTotalSalaryGross(employees));
            Console.WriteLine($"\nThe total neto salary for the employees");
            Console.WriteLine(SalaryCalculator.CalculateTotalNetSalary(employees));

        }

        public static void ChangeSalary(List<EmployeeBase> employees)
        {

            var e = SearchEmployee(employees);
            if (e == null)
            {
                Console.WriteLine("No employee was found.");
                return;
            }

            Console.WriteLine($"Name: {e.Name}");
            Console.WriteLine($"Current base salary: {e.GetSalary()}");
            Console.Write($"\nWhat new base salary should {e.Name} receive: ");

            var input = Console.ReadLine();
            double newSalary;
            if (!double.TryParse(input, out newSalary))
            {
                Console.WriteLine("invalid salary");
                return;
            }

            var updated = e.SetBaseSalary(newSalary);
            Console.WriteLine($"\nBase salary updated. New base salary for {e.Name}: {updated}");

        }

        public static void SortEmployees(List<EmployeeBase> employees)
        {
            Console.WriteLine("Do you want to sort by [N]ame or [S]alary ?");

            string input = Console.ReadLine().ToLower();

            if (input == "n")
            {
                employees = employees.OrderBy(e => e.Name).ToList();
                foreach (EmployeeBase e in employees)
                {
                    Console.WriteLine(e);
                }
                return;
            }
            else if (input == "s")
            {
                employees = employees.OrderByDescending(e => e.GetSalary()).ToList();
                foreach (EmployeeBase e in employees)
                {
                    Console.WriteLine(e);
                }
                return;
            }
            Console.WriteLine("Invalid choice, exiting");

        }
    }
}
