using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooPark;

namespace ZooPark
{
    class Tiger : Feline
    {
        private String stripeColour;
        

        public Tiger(String name, String diet, String location, String colour, 
            int age, double weight, String species, String stripeColour )
            : base(name, diet, location, colour, age, weight, species)
        {
            this.stripeColour = stripeColour;
        }

        public override void makeNoise()
        {
            Console.WriteLine("ROAAR");
        }

        public override void eat()
        {
            Console.WriteLine("I can eat 20lbs of meat! ");
            
        }


        public override void migrate()
        {
            Console.WriteLine("the tiger was moved from savannah to jungle.");
        }

    }
}
