using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poly2
{
    public class Cat : Animal
    {
        override public void Greeting()
        {
            Console.WriteLine("Cat: Meow!");
        }
    }
}
