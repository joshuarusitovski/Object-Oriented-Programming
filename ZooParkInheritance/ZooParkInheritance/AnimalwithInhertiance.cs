using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooPark
{
    internal class Animal
    {
        private String name;
        private String diet;
        private String location;
        private String colour;
        private int age;
        private double weight;

        public Animal(String name, String diet, String location, String colour, int age, double weight)
        {
            this.name = name;
            this.diet = diet;
            this.location = location;
            this.colour = colour;
            this.age = age;
            this.weight = weight;
        }

        public virtual void eat()
        {
            Console.WriteLine("An animal eats something");

        }

        public virtual void makeNoise()
        {
            Console.WriteLine("this animal will make a noise");

        }

        public virtual void sleep()
        {
            Console.WriteLine(this.name + " rested and went to sleep.");

        }

        public virtual void migrate()
        {
            Console.WriteLine("An animal will move to a new enclosure. "); 
        }

        





    }
}
