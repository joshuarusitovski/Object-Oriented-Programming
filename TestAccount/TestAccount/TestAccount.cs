namespace TestAccount
{
    internal class TestAccount
    {
        static void Main(string[] args)
        {
            Account david = new Account("david", 0);

            david.Deposit(200);
            david.Withdraw(50);

            Console.WriteLine(david.Name);

            david.Print();

        }
    }
}