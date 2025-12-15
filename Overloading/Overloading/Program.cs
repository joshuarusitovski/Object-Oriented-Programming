namespace Overloading
{
    internal class Overloading
    {
        public static void methodToBeOverloaded(String name)
        {
            Console.WriteLine("Name:" +  name);

        }

        public static void methodToBeOverloaded(String name , int age)
        {
            Console.WriteLine("Name: " + name + "\nAge: " + age.ToString());
        }

        static void Main(string[] args)
        {
            methodToBeOverloaded("greg");
            methodToBeOverloaded("susan", 21);
        }
    }
}