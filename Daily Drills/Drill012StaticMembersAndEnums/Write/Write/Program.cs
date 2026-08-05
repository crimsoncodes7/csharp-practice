namespace Write;

class Program
{
    enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }
    
    static void Main(string[] args)
    {
        OrderStatus[] statuses = Enum.GetValues<OrderStatus>();
        foreach (var status in statuses)
        {
            Console.WriteLine($"{status}: {GetStatusMessage(status)}");
        }
    }

    static string GetStatusMessage(OrderStatus status) => status switch
    {
        OrderStatus.Pending => "Order received",
        OrderStatus.Processing => "Order is being prepared",
        OrderStatus.Shipped => "Order is on the way",
        OrderStatus.Delivered => "Order delivered",
        OrderStatus.Cancelled => "Order cancelled",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };
}