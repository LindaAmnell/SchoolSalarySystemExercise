using SchoolSalarySystem.Models;

namespace SchoolSalarySystem.Services
{
    public static class SalaryCalculator
    {

        public static double ApplyingTax(EmployeeBase e)
        {
            double tax = e.GetSalary() * 0.3;

            double netoSalary = e.GetSalary() - tax;


            return e.SetBaseSalary(netoSalary);
        }

        public static double AddingBonuses(double salary, int bonus)
        {

            double newSalary = salary + bonus;

            return newSalary;
        }

        public static double CalculateTotalSalaryGross(List<EmployeeBase> employees)
        {
            double totalBruttoSalary = 0;


            foreach (EmployeeBase e in employees)
            {
                totalBruttoSalary += e.GetSalary();

            }
            return totalBruttoSalary;
        }

        public static double CalculateTotalNetSalary(List<EmployeeBase> employees)
        {

            double totalNetoSalary = 0;

            foreach (EmployeeBase e in employees)
            {
                totalNetoSalary += SalaryCalculator.ApplyingTax(e);

            }

            return totalNetoSalary;
        }


    }
}
