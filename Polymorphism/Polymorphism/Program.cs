namespace Polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Bird> birds = new List<Bird>();
            Bird bird1 = new Bird();
            bird1.Name = "francis";

            Bird bird2 = new Bird();
            bird2.Name = "george";

            Penguin penguin1 = new Penguin();
            penguin1.Name = "dale";

            Penguin penguin2 = new Penguin();
            penguin2.Name = "happy feet";

            Duck duck1 = new Duck();
            duck1.Name = "jonathan";
            duck1.Size = 15;
            duck1.Kind = "decoy";

            Duck duck2 = new Duck();
            duck2.Name = "gregory";
            duck2.Size = 18;
            duck2.Kind = "Mallard";

            birds.Add(bird1);
            birds.Add(bird2);
            birds.Add(penguin1);
            birds.Add(penguin2);
            birds.Add(duck1); 
            birds.Add(duck2);

            foreach (Bird bird in birds)
            {
                Console.WriteLine(bird);
            }




            Console.WriteLine(bird1.ToString());
            bird1.fly();

            Console.WriteLine(bird2.ToString());
            bird2.fly();

            Console.WriteLine();

            
            

            Console.WriteLine(penguin1.ToString());
            penguin1.fly();

            Console.WriteLine(penguin2.ToString());
            penguin2.fly();

            Console.WriteLine();

            

            

            Console.WriteLine(duck1.ToString());

            Console.WriteLine(duck2.ToString());
            

            Console.WriteLine();

            List<Duck> ducks = new List<Duck>()
            { duck1, duck2 };

            IEnumerable<Bird> upcastDucks = ducks;

            List<Bird> birds1 = new List<Bird>();
            birds1.Add(new Bird() { Name = "feather" });

            birds1.AddRange(upcastDucks);

            foreach (Bird bird in birds1)
            { Console.WriteLine(bird); }



            Console.ReadLine();

        }
    }
}