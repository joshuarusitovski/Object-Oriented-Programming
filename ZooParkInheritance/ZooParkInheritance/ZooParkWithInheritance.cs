using ZooParkInheritance;

namespace ZooPark
{
    internal class ZooPark
    {
        static void Main(string[] args)
        {
            //Animal williamWolf = new Animal("William the Wolf",  "meat", "dog village", "grey", 14, 50.6);
           // Animal tonyTiger = new Animal("tony the tiger", "tiger", "meat", "big cats", "orange and black", 14, 70.1);
            //Animal eddieEagle = new Animal("eddie the eagle", "mice", "aviary", "white", 14, 50.6);

            Tiger tony = new Tiger("tony", "meat", "big cats", "orange and white", 14, 70.1, "Siberian", "black");
            Wolf william = new Wolf("william", "meat", "dog village", "grey", 12, 50.6 );
            Eagle eddie = new Eagle("eddie", "mice", "aviary", "white", 4, 13, 26.6, "bald");
            Penguin joe = new Penguin("joe", "fish", "ice kingdom", "white and black", 6, 22.2, 18.6, "emperor");
            Lion alex = new Lion("alex", "meat", "big cats", "beige", 13, 180.3, "African"); 


            tony.makeNoise();
            william.makeNoise();
            eddie.makeNoise();
            joe.makeNoise();
            alex.makeNoise();

            Console.WriteLine();

            tony.eat();
            william.eat();
            eddie.eat();
            joe.eat();
            alex.eat();

            Console.WriteLine();

            tony.migrate();
            william.migrate();
            eddie.migrate();
            joe.migrate();
            alex.migrate();

            Console.WriteLine();

            tony.sleep();
            william.sleep();
            eddie.sleep();
            joe.sleep();
            alex.sleep();

            Console.WriteLine();

            joe.layEgg();
            eddie.layEgg();

            Console.WriteLine();

            joe.fly();
            eddie.fly();

            Console.WriteLine();


            Animal baseAnimal = new Animal("name", "diet", "location", "colour", 0, 0.0);
            baseAnimal.makeNoise();
            baseAnimal.sleep();
            baseAnimal.eat();
            baseAnimal.migrate();

            Console.ReadLine();




        }
    }
}