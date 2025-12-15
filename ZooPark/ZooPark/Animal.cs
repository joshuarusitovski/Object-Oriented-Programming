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
        private String type;
        private String diet;
        private String location;
        private String colour;
        private int age;
        private double weight;

        public Animal(String name, String type, String diet, String location, String colour, int age, double weight)
        {
            this.name = name;
            this.diet = diet;
            this.type = type;
            this.location = location;
            this.colour = colour;
            this.age = age;
            this.weight = weight;
        }

        public void eat()
        {
            if (this.diet == "meat")
            { eatMeat(); }
            else
            { eatMice(); }

        }

        public void makeNoise()
        {
            if (this.type == "wolf")
            { makeWolfNoise(); }
            else if (this.type == "tiger")
            { makeTigerNoise(); }
            else
            { makeEagleNoise(); }

        }

        public void sleep()
        {
            Console.WriteLine(this.name + " rested and went to sleep.");

        }

        public void makeTigerNoise()
        {
            Console.WriteLine(this.name + " roared.");
        }

        public void makeWolfNoise()
        {
            Console.WriteLine(this.name + " howled.");
        }
        
        public void makeEagleNoise()
        {
            Console.WriteLine(this.name + " cried.");
        }

        public void eatMice()
        {
            Console.WriteLine(this.name + " just ate 0.2kgs of mice.");
            this.weight = this.weight + 0.2;
        }

        public void eatMeat()
        {
            Console.WriteLine(this.name + " just ate 1.8kg of meat.");
            this.weight = this.weight + 1.8;
        }





    }
}
