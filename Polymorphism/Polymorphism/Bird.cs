using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Bird
    {
        public String Name { get; set; } 

        public virtual void fly()
        {
            Console.WriteLine("flap, flap, flap.");
        }

        public override string ToString()
        {
            return "A bird named " + Name;
        }
    }
}
