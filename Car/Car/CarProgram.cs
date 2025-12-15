namespace Car
{
    internal class CarProgram
    {
        static void Main(string[] args)
        {
            Car bmw = new Car(2.9, 0, 0);

            bmw.addFuel(40);
            bmw.setTotalMiles(10);

            Console.WriteLine("Car fuel efficiency (mpg): " + bmw.getFuelEfficiency() + "\nFuel in tank (L): " + bmw.getFuel()
                                + "\nMiles Driven: " + bmw.getTotalMiles());

            Console.WriteLine();
            double fuelCost = bmw.printFuelCost();
            Console.WriteLine("The Current fuel cost is " + fuelCost.ToString("C"));

            bmw.drive(13);

            Console.WriteLine();
            Console.WriteLine("Car fuel efficiency (mpg): " + bmw.getFuelEfficiency() + "\nFuel in tank (L): " + bmw.getFuel()
                                + "\nMiles Driven: " + bmw.getTotalMiles());
        }
    }
}