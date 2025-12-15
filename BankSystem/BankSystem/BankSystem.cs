using System.Xml.Linq;

namespace BankSystem
{ 
    enum MenuOption
    {
        AddAccount = 1,
        Withdraw,
        Deposit,
        Transfer,
        Print,
        Quit
    }


    internal class BankSystem
    {

        static MenuOption ReadUserOption()
        {
            MenuOption choice;
            int input;

            do
            {
                Console.WriteLine("Select an option:");
                Console.WriteLine("1.Add an Account");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Transfer");
                Console.WriteLine("5. Print");
                Console.WriteLine("6. Quit");

                input = Convert.ToInt32(Console.ReadLine());

                if (input >= 1 && input <= 6)
                {
                    choice = (MenuOption)input;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option. Please select a valid option.");
                }
            } while (true);

            return choice;
        }

        public static String ReadString(String prompt)
        {
            Console.Write(prompt + ": ");
            return Console.ReadLine();
        }


        static void DoAddAccount(Bank bank)
        {
            string newName = ReadString("Please give a name for the new account: ");

            Console.Write("Please give a starting balance to the account: ");
            decimal newBalance = Convert.ToDecimal(Console.ReadLine());

            Account account = new Account(newName, newBalance);
            bank.AddAccount(account); // Call the AddAccount method on the bank object

            Console.WriteLine("Account added successfully.");
        }

        static void DoDeposit(Bank bank)
        {
            Console.WriteLine("What account would you like to deposit into? ");
            Account account = FindAccount(bank);

            if (account != null)
            {
                Console.Write("How much would you like to deposit? ");
                decimal amount = Convert.ToDecimal(Console.ReadLine());

                DepositTransaction transaction = new DepositTransaction(account, amount);
                bank.ExecuteTransaction(transaction);
                transaction.Print();
            }
        }


        static void DoTransfer(Bank bank)
        {
            Console.WriteLine("Transfer from which account?? ");
            Account fromAccount = FindAccount(bank);

            Console.WriteLine("Receive Transfer in which account?? ");
            Account toAccount = FindAccount(bank);

            if (fromAccount != null && toAccount != null)
            {
                Console.Write("How much would you like to transfer? ");
                decimal amount = Convert.ToDecimal(Console.ReadLine());
                TransferTransaction transaction = new TransferTransaction(fromAccount, toAccount, amount);
                bank.ExecuteTransaction(transaction);
                transaction.Print();
            }
        }

        static void DoWithdraw(Bank bank)
        {
            Console.WriteLine("What account would you like withdraw from? ");
            Account account = FindAccount(bank);

            if (account != null)
            {
                Console.Write("How much would you like to withdraw? ");
                decimal amount = Convert.ToDecimal(Console.ReadLine());

                WithdrawTransaction transaction = new WithdrawTransaction(account, amount);
                bank.ExecuteTransaction(transaction);
                transaction.Print();
            }


        }

        static void DoPrint(Bank bank)
        {
            Account account = FindAccount(bank);
            account.Print();
        }

        private static Account FindAccount(Bank bank)
        {
            string name = ReadString("Enter the account name");
            Account account = bank.GetAccount(name);

            if (account == null)
            {
                Console.WriteLine("That account name does not exist at this bank");
            }
            return account;
        }


        static void Main(string[] args)
        {
            MenuOption option;
            
            Bank bank = new Bank();


            do
            {
                option = BankSystem.ReadUserOption();

                switch (option) 
                {
                    case MenuOption.AddAccount:
                        BankSystem.DoAddAccount(bank);
                        break; 
                    case MenuOption.Withdraw: 
                        BankSystem.DoWithdraw(bank);
                        break;
                    case MenuOption.Deposit:
                        BankSystem.DoDeposit(bank);
                        break;
                    case MenuOption.Transfer:
                        BankSystem.DoTransfer(bank);
                        break;
                    case MenuOption.Print:
                        BankSystem.DoPrint(bank);
                        break;
                    case MenuOption.Quit:
                        Console.WriteLine("Thanks for using!");
                        break;
                    default:
                        Console.WriteLine("Invalid option, try again.");
                        break;

                }

            } while (option != MenuOption.Quit);
        }
    }
}