using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    class Penguin : Bird
    {
        public override void fly()
        {
            Console.WriteLine("penguins cannot fly. "); 

        }

        public override String ToString()
        {
            return "A penguin named " + base.Name;
        }


    }
}
