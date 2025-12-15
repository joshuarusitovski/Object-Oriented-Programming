namespace DivisibleFour
{
    internal class DivisibleFour
    {
        static void Main(string[] args)
        {
            int numberN;

            Console.Write("Enter a number greater than 3: ");
            numberN = Convert.ToInt32(Console.ReadLine());

            for (int i = 1;  i <= numberN; i++) 
            {
                if (i % 4 == 0 && i % 5 != 0)
                {
                    Console.WriteLine(i);
                }
            }

        }
    }
}