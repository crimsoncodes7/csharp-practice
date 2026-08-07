namespace SmallProblem;

class Program
{
    static void Main(string[] args)
    {
        Product keyboard = new Product("Keyboard", 49.99m);
        Product mouse = new Product("Mouse", 24.50m);
        Product monitor = new Product("Monitor", 179.99m);

        Order order = new Order("Crimson");
        
        Console.WriteLine(order.AddProduct(keyboard, 1) ? "Product added" : "Invalid Quantity.");
        Console.WriteLine(order.AddProduct(mouse, 2) ? "Product added" : "Invalid Quantity.");
        Console.WriteLine(order.AddProduct(keyboard, 2) ? "Product added" : "Invalid Quantity.");
        Console.WriteLine(order.AddProduct(monitor, 1) ? "Product added" : "Invalid Quantity.");

        Console.WriteLine();

        order.PrintOrder();
        Console.WriteLine();
        
        Console.WriteLine(order.ChangeQuantity(mouse.Name, 4) ? "Quantity updated" : "Invalid quantity or product.");
        Console.WriteLine(order.ChangeQuantity(monitor.Name, 0) ? "Quantity updated" : "Invalid quantity or product.");
        Console.WriteLine(order.ChangeQuantity("laptop", 4) ? "Quantity updated" : "Invalid quantity or product.");
        Console.WriteLine(order.ChangeQuantity(keyboard.Name, -2) ? "Quantity updated" : "Invalid quantity or product.");

        Console.WriteLine();
        
        order.PrintOrder();
    }
}

class Product
{
    public string Name { get; }
    public decimal Price { get; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}

class OrderItem
{
    public Product Product { get; }
    public int Quantity { get; set; }

    public OrderItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }
}

class Order
{
    private static int nextID = 1;
    public int Id { get; }
    public string CustomerName { get; }
    private readonly List<OrderItem> items;

    public Order(string name)
    {
        CustomerName = name;
        Id = nextID;
        nextID++;
        items = new List<OrderItem>();
    }
    
    public bool AddProduct(Product product, int quantity)
    {
        if (quantity < 1)
        {
            return false;
        }

        foreach (OrderItem existingItem in items)
        {
            if (string.Equals(
                    existingItem.Product.Name,
                    product.Name,
                    StringComparison.OrdinalIgnoreCase))
            {
                existingItem.Quantity += quantity;
                return true;
            }
        }

        items.Add(new OrderItem(product, quantity));
        return true;
    }

    public bool ChangeQuantity(string productName, int newQuantity)
    {
        if (newQuantity < 1) return false;
        foreach (var item in items)
        {
            if (string.Equals(item.Product.Name, productName, StringComparison.CurrentCultureIgnoreCase))
            {
                item.Quantity = newQuantity;
                return true;
            }
        }
        return false;
    }

    public decimal CalculateTotal()
    {
        decimal sum = 0;
        
        foreach (var item in items)
        {
            sum += item.Product.Price * item.Quantity;
        }

        return sum;
    }

    public void PrintOrder()
    {
        Console.WriteLine($"Order {Id} - {CustomerName}");
        foreach (var item in items)
        {
            Console.WriteLine($"{item.Product.Name} x {item.Quantity} - {item.Product.Price * item.Quantity :C2}");
        }

        Console.WriteLine($"Total: {CalculateTotal():C2}");
    }
}