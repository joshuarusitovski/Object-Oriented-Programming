namespace MobileApp
{
    internal class MobileProgram
    {
        static void Main(string[] args)
        {
            Mobile jimMobile = new Mobile("Monthly", "Samsung Galaxy S6", "07712223344");

            jimMobile.setAccType("PAYG");
            jimMobile.setDevice("iPhone 6S");
            jimMobile.setNumber("07713334466");
            jimMobile.setBalance(15.50);

            Console.WriteLine("Account type: " + jimMobile.getAccType() + "\nMobile Number: " + jimMobile.getNumber()
                                + "\nDevice: " + jimMobile.getDevice() + "\nBalance: " + jimMobile.getBalance());

            Console.WriteLine();
            jimMobile.addCredit(10.0);
            jimMobile.makeCall(5);
            jimMobile.sendText(2);

            Console.ReadLine();
            Console.WriteLine();

            Mobile gregMobile = new Mobile("Monthly", "iPhone X", "07712224747");

            Console.WriteLine("Account type: " + gregMobile.getAccType() + "\nMobile Number: " + gregMobile.getNumber()
                                + "\nDevice: " + gregMobile.getDevice() + "\nBalance: " + gregMobile.getBalance());

            Console.WriteLine();
            gregMobile.addCredit(22.50);
            gregMobile.makeCall(6);
            gregMobile.sendText(7);


        }
    }
}