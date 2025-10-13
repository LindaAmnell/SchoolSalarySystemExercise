using SchoolSalarySystem.Models;
using SchoolSalarySystem.Services;

namespace SchoolSalarySystem.UI
{
    public static class Menu
    {

        public static void StartMenu()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("[1] Add emplyees ");
                Console.WriteLine("[2] See all employees ");
                Console.WriteLine("[3] Pay salary");
                Console.WriteLine("[4] Search employee");
                Console.WriteLine("[5] Delete employee");
                Console.WriteLine("[6] Change Salary ");
                Console.WriteLine("[7] Sort ");
                Console.WriteLine("[8] Quit ");

                Console.Write("What do you whant to do: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        EmployeeBase newEmployee = Helper.Add();
                        if (newEmployee != null)
                        {
                            EmployeeService.AddEmployees(newEmployee);
                        }
                        Console.WriteLine("Press any key to return..");
                        Console.ReadKey();
                        break;
                    case "2":
                        Helper.SeeAllEmployees(EmployeeService.employeesList);
                        break;
                    case "3":
                        //pay
                        break;
                    case "4":
                        Helper.SearchEmployee(EmployeeService.employeesList);
                        break;
                    case "5":
                        Console.Clear();
                        Console.Write("who do you want to delete: ??n");
                        Console.Write("Enter a name to delete the employee: ");
                        EmployeeBase e = Helper.ChoseEmploye(EmployeeService.employeesList);
                        if (e != null)
                        {
                            EmployeeService.DeleteEmployee(e);
                        }
                        Console.WriteLine("Press any key to return..");
                        Console.ReadKey();
                        break;
                    case "6":
                        Helper.ChangeSalary(EmployeeService.employeesList);
                        Console.ReadKey();
                        break;
                    case "7":
                        Helper.SortEmployees(EmployeeService.employeesList);
                        Console.WriteLine("Press any key to return..");
                        Console.ReadKey();
                        break;
                    case "8":
                        isRunning = false;
                        Console.WriteLine("Leaving...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }

        public static EmployeeBase ChooseRole(string name, int salary, int years)
        {
            bool isRunning = true;
            EmployeeBase employee = null;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("Select Employee Role:");
                Console.WriteLine("[1] Teacher");
                Console.WriteLine("[2] Course Administrator");
                Console.WriteLine("[3] Administrator");
                Console.WriteLine("[4] Exit");
                Console.Write("What role dose the employee has: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("What subject do you have: ");
                        string subject = Console.ReadLine();
                        Console.Write("How many classes do ypu hav in a week? ");
                        int classes = int.Parse(Console.ReadLine());
                        employee = new Teacher(name, salary, years, subject, classes);
                        isRunning = false;
                        break;
                    case "2":
                        Console.Write("How many courses do you have:  ");
                        int activeCourses = int.Parse(Console.ReadLine());
                        employee = new CourseAdministrator(name, salary, years, activeCourses);
                        isRunning = false;
                        break;
                    case "3":
                        Console.Write("What department do you work in? ");
                        string department = Console.ReadLine();
                        employee = new Administrator(name, salary, years, department);
                        isRunning = false;
                        break;
                    case "4":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }
            }
            return employee;
        }
    }
}
