namespace SmallProblem;

class Program
{
    struct Product
    {
        public string Name;
        public double Price;
        public int Quantity;

        public Product(string name, double price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }
    
    static void Main(string[] args)
    {
        List<Product> products = new List<Product>
        {
            new Product("Keyboard", 49.99, 3),
            new Product("Mouse", 24.50, 5),
            new Product("Monitor", 179.99, 2)
        };
        
        PrintProducts(products);

        Console.WriteLine($"Inventory Value: {CalculateInventoryValue(products):C2}");

        Console.Write("Product to update: ");
        string product = Console.ReadLine();
        Console.Write("New Quantity: ");
        int quantity = Convert.ToInt32(Console.ReadLine());
        
        Console.WriteLine(UpdateQuantity(products, product, quantity) ? "Quantity Updated" : "Invalid Product or Quantity");
        PrintProducts(products);
    }

    static void PrintProducts(List<Product> products)
    {
        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C2} - Quantity: {product.Quantity}");
        }
    }

    static double CalculateInventoryValue(List<Product> products)
    {
        double sum = 0;
        foreach (var product in products)
        {
            sum += product.Price * product.Quantity;
        }
        return sum;
    }

    static int FindProductIndex(List<Product> products, string name)
    {
        int index;
        for (index = 0; index < products.Count; index++)
        {
            if (products[index].Name.ToLower() == name.ToLower()) return index;
        }
        return -1;
    }

    static bool UpdateQuantity(List<Product> products, string name, int newQuantity)
    {
        if (newQuantity < 0) return false;
        
        int index = FindProductIndex(products, name);
        if (index == -1) return false;

        Product product = products[index];
        product.Quantity = newQuantity;
        products[index] = product;
        
        return true;
    }
}