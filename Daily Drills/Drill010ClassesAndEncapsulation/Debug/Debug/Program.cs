namespace Debug;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount("Crimson", 100);

        account.Deposit(50);

        Console.WriteLine($"Owner: {account.Owner}");
        Console.WriteLine($"Balance: {account.Balance}");
    }
    
    class BankAccount
    {
        public string Owner;
        public double Balance;

        public BankAccount(string owner, double openingBalance)
        {
            Owner = owner; // Opposite way round.
            Balance = openingBalance;
        }

        public void Deposit(double amount)
        {
            Balance += amount; // Replaced the balance by assigning the amount to it, rather than adding. 
        }
    }
}