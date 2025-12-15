using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car
{
    internal class Car
    {
        private const double COST_PER_LITRE = 1.385;
        private const double LITRES_IN_GALLON = 4.546;

        private double fuelEfficiency;
        private double fuelLevel = 0;
        private double milesDriven = 0;

        public Car(double fuelEfficiency, double fuellevel, double milesDriven)
        {
            this.fuelEfficiency = fuelEfficiency;
            this.fuelLevel = fuellevel;
            this.milesDriven = milesDriven;
        }

        public double getFuel()
        {
            return this.fuelLevel;
        }
        public double getTotalMiles()
        {
            return this.milesDriven;
        }
        public double getFuelEfficiency()
        {
            return this.fuelEfficiency;
        }

        public void setTotalMiles(double miles)
        {
            this.milesDriven = miles;
        }

        public double printFuelCost()
        {
            return COST_PER_LITRE;
        }

        public void addFuel(double litres)
        {
            double cost = calcCost(litres);
            this.fuelLevel += litres;

            Console.WriteLine("You have successfully added " + litres.ToString() + " litres to the tank, costing " + 
                                cost.ToString("C"));
        }

        public double calcCost(double litres) 
        {
            double cost = COST_PER_LITRE * litres;
            return cost;

        }

        public double convertToLitres(double gallons)
        {
            double litres = LITRES_IN_GALLON * gallons;
            return litres;
        }

        public void drive(double miles)
        {
            this.milesDriven += miles;
            double gallonsUsed = miles / this.fuelEfficiency;
            double litresUsed = convertToLitres(gallonsUsed);

            this.fuelLevel -= litresUsed;

            double cost = calcCost(litresUsed);
            Console.WriteLine("This journey had a total fuel cost of " +  cost.ToString("C"));


        }

    }

}
