using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooPark;

namespace ZooPark
{
    class Wolf : Animal
    {

        public Wolf(String name, String diet, String location, String colour,
            int age, double weight)
            : base(name, diet, location, colour, age, weight)
        {
            
        }

        public override void makeNoise()
        {
            Console.WriteLine("the wolf howled . ");
        }

        public override void eat()
        {
            Console.WriteLine("I can eat 10lbs of meat!");

        }

        public override void migrate()
        {
            Console.WriteLine("the wolf was moved from alphine to tundra.");
        }


    }
}
