namespace GuessingNumber
{
    internal class GuessingNumber
    {
        static void Main(string[] args)
        {
            int number;

            Console.Write("User 1, pick a number between 1 and 10 for a friend to guess: ");
            number = Convert.ToInt32(Console.ReadLine());

            Console.Write("User 2, guess a number between 1 and 10: ");
            int guess = Convert.ToInt32(Console.ReadLine());

            while (guess != number)
            {
                Console.Write("incorrect guess, try again: ");
                guess = Convert.ToInt32(Console.ReadLine());
            }


            if (guess == number)
            {
                Console.WriteLine("You Have guessed the number!! Well done!");
            }
        }
    }
}