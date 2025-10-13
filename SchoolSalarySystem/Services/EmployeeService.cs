using SchoolSalarySystem.Models;

namespace SchoolSalarySystem.Services
{
    public static class EmployeeService
    {
        public static List<EmployeeBase> employeesList = new List<EmployeeBase>()
            {
                new Teacher("Linda", 18000, 3, "No", 3),
                new Administrator("Sebastian", 19000, 5, "Hr"),
                new CourseAdministrator("Emma", 18000, 6, 4 )

            };


        public static void AddEmployees(EmployeeBase e)
        {
            employeesList.Add(e);
            Console.WriteLine($"{e.Name} added successfully!");

        }

        public static List<EmployeeBase> GetAllEmployes()
        {
            return employeesList;
        }

        public static void DeleteEmployee(EmployeeBase e)
        {
            employeesList.Remove(e);
            Console.WriteLine($"{e.Name} was deleted");
        }
    }

}
