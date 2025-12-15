using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooPark;

namespace ZooParkInheritance
{
    class Lion : Feline
    {
        


        public Lion(String name, String diet, String location, String colour,
            int age, double weight, String species)
            : base(name, diet, location, colour, age, weight, species)
        {
            
        }

        public override void makeNoise()
        {
            Console.WriteLine("ROAAR (but louder)");
        }

        public override void eat()
        {
            Console.WriteLine("I can eat 30lbs of meat! ");

        }


        public override void migrate()
        {
            Console.WriteLine("the lion was moved from savannah to plains.");
        }

    }
}
