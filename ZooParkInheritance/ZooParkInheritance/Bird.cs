using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooPark;

namespace ZooParkInheritance
{
    class Bird : Animal
    {

        private String species;
        private double wingspan;

        public Bird(String name, String diet, String location, String colour,
            int age, double weight, double wingspan, String species)
            : base(name, diet, location, colour, age, weight)
        {
            this.species = species;
            this.wingspan = wingspan;

        }

        public virtual void fly()
        {
            Console.WriteLine("The eagle flew around for a while ");
        }

        public void layEgg()
        { Console.WriteLine("the bird layed an egg"); }

        /*public override void makeNoise()
        {
            Console.WriteLine("the eagle cried. ");
        }

        public override void eat()
        {
            Console.WriteLine("I can eat 1lbs of mice! ");

        }

        public override void migrate()
        {
            Console.WriteLine("the eagle was moved from desert to city.");
        }*/



    }
}
