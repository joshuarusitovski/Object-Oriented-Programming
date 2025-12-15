using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    internal class Employee
    {
        private string name;
        private double salary;

        public Employee(string employeeName, int employeeSalary)
        {
            this.name = employeeName;
            this.salary = employeeSalary;
        }

        public String getName()
        {
            return this.name;
        }
        public String getSalary()
        {
            return this.salary.ToString("C");
        }

        public void raiseSalary(double percentage)
        {
            this.salary += 0.01 * percentage;
            Console.WriteLine("Successfully raised salary to " +  getSalary());
        }

        public void tax()
        {
            if (salary >= 180000)
            {
                double percentage = salary - 180000;
                double tax_salary = salary - (54096 + (0.45 * percentage));
                Console.WriteLine("After tax, your salary is  " + tax_salary.ToString("C"));
            }
            else if (salary >= 90000 &&  salary < 180000)
            {
                double percentage = salary - 90000;
                double tax_salary = salary - (20797 + (0.37 * percentage));
                Console.WriteLine("After tax, your salary is  " + tax_salary.ToString("C"));
            }
            else if (salary >= 37000 && salary < 90000)
            { 
                double percentage = salary - 37000;
                double tax_salary = salary - (3572 + (32.5 * percentage));
                Console.WriteLine("After tax, your salary is  " + tax_salary.ToString("C"));
            }
            else if (salary >= 18201 && salary < 37000)
            {
                double percentage = salary - 18200;
                double tax_salary = salary - 0.19 * percentage;
                Console.WriteLine("After tax, your salary is  " + tax_salary.ToString("C"));
            }
            else
            {
                Console.WriteLine("You have paid no tax! Your salary has not changed ");
            }
        }

    }
}
