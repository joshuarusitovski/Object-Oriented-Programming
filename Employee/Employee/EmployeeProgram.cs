namespace Employee
{
    internal class EmployeeProgram
    {
        static void Main(string[] args)
        {
            Employee joseph = new Employee("Joseph", 36000);

            Console.WriteLine("Employee name: " + joseph.getName() + "\nEmployee salary: " + joseph.getSalary() );

            Console.WriteLine("Tax time!");

            joseph.tax();
            joseph.tax();


            Console.ReadLine();


           
        }
    }
}