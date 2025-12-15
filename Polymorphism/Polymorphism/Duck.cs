using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    class Duck : Bird 
    {
        public double Size { get; set; }
        public String Kind { get; set; }

        public override string ToString()
        {
            return "A duck named " + base.Name + " is a " + Size + " inch " + Kind;
        }
    }
}
