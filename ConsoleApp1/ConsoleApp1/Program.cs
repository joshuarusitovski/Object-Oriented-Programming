using System.Linq.Expressions;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Number of Students ");
            int NumStudents = GetInput();

            Console.WriteLine("Number of Tables: ");
            int NumTables = GetInput();

            double StudentsOnTables = (double)NumStudents / NumTables;

            Console.WriteLine(
                    $"On Average, There are {StudentsOnTables}" +
                    $" number of students per table."
                );
        }

        private static int GetInput()
        {
            while (true)
            {
                try
                {
                    return Convert.ToInt32(Console.ReadLine());
                }
                catch(Exception)
                {
                        Console.WriteLine("Wrong Input");
                }
            }
        }
    }
}