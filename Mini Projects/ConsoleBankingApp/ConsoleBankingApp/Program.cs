namespace ConsoleBankingApp;

class Program
{
    static void Main(string[] args)
    {
        decimal balance = 0;
        int transactionCount = 0; 
        int option;
        
        string[] transactionTypes = new string[20];
        decimal[] transactionAmounts = new decimal[20];
        decimal[] resultingBalances = new decimal[20];
        
        do
        {
            option = DisplayMenu();
            HandleMenuChoice(option, ref balance, ref transactionCount, transactionTypes, transactionAmounts, resultingBalances);
        } while (option != 5);

    }

    static int DisplayMenu()
    {
        Console.WriteLine("=== Console Banking App ===");
        Console.WriteLine();

        Console.WriteLine("1. Deposit \n2. Withdraw \n3. View balance \n4. View transaction history \n5. Exit");
        Console.WriteLine();
        
        int option = GetValidNumber("Select an option: ", 1, 5);

        return option;
    }

    static void HandleMenuChoice(int choice, ref decimal balance, ref int transactionCount, string[] transactionTypes, decimal[] transactionAmounts, decimal[] resultingBalances)
    {
        switch (choice)
        {
            case 1: 
                Deposit(ref balance, ref transactionCount, transactionTypes, transactionAmounts, resultingBalances);
                break;
            case 2: 
                Withdraw(ref balance, ref transactionCount, transactionTypes, transactionAmounts, resultingBalances);
                break;
            case 3: 
                ViewBalance(balance);
                break;
            case 4: 
                ViewTransactions(transactionCount, transactionTypes, transactionAmounts, resultingBalances);
                break;
            case 5:
                Console.WriteLine($"Final balance: {balance:C2}");
                Console.WriteLine("Goodbye.");
                return;
        }
    }

    static T GetValidNumber<T>(string prompt, T minimum, T? maximum = null) where T : struct, IParsable<T>, IComparable<T>
    {
        bool validInput;
        T number;
        do
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            
            validInput = T.TryParse(input, null,  out number);
            if (!validInput)
            {
                Console.WriteLine(maximum.HasValue
                    ? $"Please enter a number between {minimum} and {maximum.Value}."
                    : $"Please enter a number greater than or equal to {minimum}.");
            }
            else if (number.CompareTo(minimum) < 0) Console.WriteLine($"Please enter a number greater than or equal to {minimum}.");
            else if (maximum.HasValue && number.CompareTo(maximum.Value) > 0) Console.WriteLine($"Please enter a number lower than or equal to {maximum.Value}.");
            Console.WriteLine();
            
        } while (!validInput || number.CompareTo(minimum) < 0 || (maximum.HasValue && number.CompareTo(maximum.Value) > 0));
        
        return number;
    }

    static void Deposit(ref decimal balance, ref int transactionCount, string[] transactionTypes, decimal[] transactionAmounts, decimal[] resultingBalances)
    {
        if(!HasTransactionCapacity(transactionCount, transactionTypes)) return;
        decimal amount = GetValidNumber("Enter deposit amount (0 to cancel): ", 0m);
        if (amount == 0)
        {
            Console.WriteLine("Deposit cancelled.");
            return;
        }
        balance += amount;
        Console.WriteLine();
        Console.WriteLine($"{amount:C2} deposited successfully.");
        ViewBalance(balance);
        SaveTransaction("Deposit", amount, balance, ref transactionCount, transactionTypes, transactionAmounts, resultingBalances);
    }

    static void Withdraw(ref decimal balance, ref int transactionCount, string[] transactionTypes, decimal[] transactionAmounts, decimal[] resultingBalances)
    {
        if(!HasTransactionCapacity(transactionCount, transactionTypes)) return;
        decimal amount = GetValidNumber("Enter withdrawal amount (0 to cancel): ", 0m, balance);
        if (amount == 0)
        {
            Console.WriteLine("Withdrawal cancelled.");
            return;
        }
        balance -= amount;
        Console.WriteLine();
        Console.WriteLine($"{amount:C2} withdrawn successfully.");
        ViewBalance(balance);
        SaveTransaction("Withdrawal", amount, balance, ref transactionCount, transactionTypes, transactionAmounts, resultingBalances);
    }

    static void ViewBalance(decimal balance)
    {
        Console.WriteLine($"Current balance: {balance:C2}");
    }

    static void ViewTransactions(int transactionCount, string[] transactionTypes, decimal[] transactionAmounts, decimal[] resultingBalances)
    {
        Console.WriteLine("=== Transaction History ===");
        Console.WriteLine();

        if (transactionCount == 0)
        {
            Console.WriteLine("No transactions have been recorded.");
            return;
        }
        
        for (int i = 0; i < transactionCount; i++)
        {
            Console.WriteLine($"{i + 1}. {transactionTypes[i]}: {transactionAmounts[i]:C2} | Balance: {resultingBalances[i]:C2}");
        }
        
    }

    static void SaveTransaction(string transactionType, decimal transactionAmount, decimal resultingBalance, ref int transactionCount, string[] transactionTypes, decimal[] transactionAmounts, decimal[] resultingBalances)
    {
        transactionTypes[transactionCount] = transactionType;
        transactionAmounts[transactionCount] = transactionAmount;
        resultingBalances[transactionCount] = resultingBalance;
        transactionCount++;
    }

    static bool HasTransactionCapacity(int transactionCount, string[] transactionTypes)
    {
        if (transactionCount < transactionTypes.Length) return true;
        Console.WriteLine("Transaction history is full.");
        Console.WriteLine("No further transactions can be made.");
        return false;
    }
}