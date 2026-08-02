namespace SmallProblem;

class Program
{
    static void Main(string[] args)
    {
        List<Payment> payments = new List<Payment>
        {
            new CardPayment(-100),
            new BankTransfer(250),
            new CashPayment(40)
        };
        
        PrintPayments(payments);
        Console.WriteLine($"Total fees: {CalculateTotalFees(payments):C2}");
        
    }

    static void PrintPayments(List<Payment> payments)
    {
        foreach (var payment in payments)
        {
            Console.WriteLine(payment.GetDescription());
        }
    }

    static double CalculateTotalFees(List<Payment> payments)
    {
        double sum = 0;
        foreach (var payment in payments)
        {
            sum += payment.CalculateFee();
        }

        return sum;
    }

    abstract class Payment
    {
        public double Amount { get; }
        
        protected Payment(double amount)
        {
            Amount = amount < 0 ? 0 : amount;
        }
        
        public abstract double CalculateFee();
        public abstract string GetDescription();
    }

    class CardPayment : Payment
    {
        public double Amount { get; }

        public CardPayment(double amount) : base(amount)
        {
        }

        public override double CalculateFee()
        {
            return Amount * 0.02;
        }

        public override string GetDescription()
        {
            return $"Card Payment: {Amount:C2} - Fee: {CalculateFee():C2}";
        }
    }

    class BankTransfer : Payment
    {
        public double Amount { get; }

        public BankTransfer(double amount): base(amount)
        {
        }

        public override double CalculateFee()
        {
            return 1.50;
        }

        public override string GetDescription()
        {
            return $"Bank Transfer: {Amount:C2} - Fee: {CalculateFee():C2}";
        }
    }

    class CashPayment : Payment
    {
        public double Amount { get; }

        public CashPayment(double amount) : base(amount)
        {
        }

        public override double CalculateFee()
        {
            return 0;
        }

        public override string GetDescription()
        {
            return $"Cash Payment: {Amount:C2} - Fee: {CalculateFee():C2}";
        }
    }
}