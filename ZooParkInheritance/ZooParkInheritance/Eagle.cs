using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooPark;

namespace ZooParkInheritance
{
    class Eagle : Bird
    {

        private String species;
        private double wingspan;

        public Eagle(String name, String diet, String location, String colour,
            int age, double weight, double wingspan, String species)
            : base(name, diet, location, colour, age, weight, wingspan, species)
        {
            this.species = species;
            this.wingspan = wingspan;

        }

        public override void makeNoise()
        {
            Console.WriteLine("the eagle cried. ");
        }

        public override void fly()
        {
            Console.WriteLine("determines whether a bird can fly ");
        }

        public override void eat()
        {
            Console.WriteLine("I can eat 1lbs of mice! ");

        }

        public override void migrate()
        {
            Console.WriteLine("the eagle was moved from desert to city.");
        }

        

    }
}
