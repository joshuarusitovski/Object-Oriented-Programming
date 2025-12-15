namespace CastingTask3
{
    internal class Microwave
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many items are you microwaving? ");
            int NumberItems = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("What is the normal Heating time in minutes? ");
            int TimeMicrowaving = Convert.ToInt32(Console.ReadLine());

            switch (NumberItems) 
            {
                case 1: Console.WriteLine(
                            $"You should microwave for {TimeMicrowaving}" +
                            $"minutes."
                    ); break;
                case 2: Console.WriteLine(
                            $"You should microwave for {(double)TimeMicrowaving * 1.5}" +
                            $"minutes"
                    ); break;
                case 3: Console.WriteLine(
                            $"You should microwave for {(double)TimeMicrowaving * 2}" +
                            $"minutes"
                    ); break;
                default: Console.WriteLine("It is not recommended to heat more than three items"); break;
            }
        }
    }
}