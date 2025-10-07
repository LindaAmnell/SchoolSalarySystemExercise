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

        public static void SearchEmployee(List<EmployeeBase> employees)
        {
            Console.Clear();
            Console.WriteLine("Search for employee");
            Console.Write("Enter name to seach for: ");
            string name = Console.ReadLine();

            EmployeeBase e = EmployeeService.GetAllEmployes()
                .FirstOrDefault(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (e != null)
            {
                Console.WriteLine($"{e.Name} was found.");
                Console.WriteLine($"Salary: {e.CalculateSalary()}");
                Console.WriteLine($"Years worked: {e.YearsWorked}");
            }
            else
            {
                Console.WriteLine($"{name} didn't exist ");
            }
            Console.WriteLine("Press any key to return..");
            Console.ReadKey();
        }


        public static EmployeeBase ChoseEmploye(List<EmployeeBase> employees)
        {
            string deleteName = Console.ReadLine();

            foreach (EmployeeBase e in employees)
            {

                if (e.Name == deleteName)
                {
                    return e;

                }

            }
            Console.WriteLine("Didn't find the employee");
            return null;
        }

    }
}
