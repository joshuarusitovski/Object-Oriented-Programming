using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooPark;

namespace ZooParkInheritance
{
    class Penguin : Bird
    {

        public Penguin(String name, String diet, String location, String colour,
            int age, double weight, double wingspan, String species)
            : base(name, diet, location, colour, age, weight, wingspan, species)
        {
         
        }

        public override void makeNoise()
        {
            Console.WriteLine("the penguin squaked. ");
        }

        public override void eat()
        {
            Console.WriteLine("I can eat 1lbs of fish ");

        }

        public override void migrate()
        {
            Console.WriteLine("the eagle was moved from Icy desert to rocky.");
        }

        public override void fly()
        {
            Console.WriteLine("the penguin tried to fly ... but he failed. ");
        }



    }
}
