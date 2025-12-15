using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooPark;

namespace ZooPark
{
    class Feline : Animal
    {
        protected String species; 
        public Feline(String name, String diet, String location, String colour,
            int age, double weight, String species) : base(name, diet, location, colour, age, weight)
        {
            this.species = species;
        }

        public override void sleep()
        {
            Console.WriteLine("this big cat fell asleep. ");
        }
    }
}
