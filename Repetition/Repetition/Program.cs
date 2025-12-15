namespace Repetition
{
    internal class Repetition
    {
        static void Main(string[] args)
        {
            int sum = 0;
            double average = 0;

            Console.Write("Calculate the sum of all integers between 1 and: ");
            int upperbound = Convert.ToInt32(Console.ReadLine());

            for (int i = 1;  i <= upperbound; i++, sum += i) 
            {
               average = (double)sum / i;
            }

            Console.WriteLine($"The sum is equal to {sum}");
            Console.WriteLine($"The average is equal to {average}");

            


            int number = 1;
            sum = 0;
            while ( number <= upperbound)
            {
                sum += number;
                average = (double)sum / number;
                number++;
            }

            Console.WriteLine($"The sum is equal to {sum}");
            Console.WriteLine($"The average is equal to {average}");


            number = 1;
            sum = 0;
            do
            {
                sum += number;
                average = (double)sum / number;
                number++;
            }
            while (number <= upperbound);

            Console.WriteLine($"The sum is equal to {sum}");
            Console.WriteLine($"The average is equal to {average}");
        }
    }
}