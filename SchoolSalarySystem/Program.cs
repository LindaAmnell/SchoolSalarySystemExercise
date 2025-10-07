using SchoolSalarySystem.UI;

namespace SchoolSalarySystem
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Menu.StartMenu();
        }

    }

}

// ===============================
// PHASE 5 — ENCAPSULATION & STATIC HELPERS
// ===============================

// TODO: (18) Encapsulate Salary Data
// - Make the BaseSalary property protected or private.
// - Create a method (e.g., SetBaseSalary) to safely change the salary with validation (no negative values).

// TODO: (19) Create a Static Salary Calculator
// - Create a static class named SalaryCalculator.
// - Add helper methods for:
//   • Applying tax (e.g., ApplyTax())
//   • Adding bonuses (e.g., AddBonus())
//   • Calculating total salary sums (e.g., CalculateTotalSalary())

// TODO: (20) Use Static Methods
// - Use the static SalaryCalculator methods in your program.
// - Calculate total gross and net salaries for all employees.

// TODO: (21) Add Bonuses per Role
// - In each specialized employee class (Teacher, Administrator, CourseAdministrator):
//   • Add role-specific bonus rules using SalaryCalculator helper methods.

// ===============================
// PHASE 6 — FINAL FEATURES & POLISH
// ===============================

// TODO: (22) Edit Salaries
// - Add a menu option that allows updating an employee’s base salary.
// - Use your SetBaseSalary() method to ensure validation and encapsulation.

// TODO: (23) Display Role Details
// - Add a method in each role class to display more detailed information.
//   • Example: Teacher shows subject and classes per week.
//   • Example: Administrator shows department name.

// TODO: (24) Sort Employees
// - Add functionality to sort employees before listing them.
//   • Option 1: Sort by name.
//   • Option 2: Sort by salary (ascending/descending).

// TODO: (25) Save and Load Data
// - Add functionality to save all employees to a text file.
// - Load employees back when the program restarts (deserialize or read lines).
// - Use System.IO for basic file operations.

// TODO: (26) Simulate Salary Payout
// - Add a final menu option to simulate salary payout.
//   • Ask for a tax rate.
//   • Calculate and display each employee’s gross and net pay.
//   • Display total payroll amount for the entire school.

