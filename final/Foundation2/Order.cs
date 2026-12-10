public class Order
{
    List<Product> _products = new List<Product>();
    private Customer _customer;
    public Order( Customer customer)
    {
        _customer = customer;
        _products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public double CalculateTotal()
    {
        double total = 0;
        foreach(Product product in _products)
        {
            total += product.ProductTotal();
        }
        return total;
    }

    public string GenerateShippingLabel()
    {
        return $"SHIPPING LABEL:\n{_customer.GetShippingLabel()}";
    }
    public void GeneratePackingLabel()
    {
        Console.WriteLine("PACKING LABEL:");
        Console.WriteLine($"{"Item:",-20}{"ProducID:",-15}{"Quantity:",-10}");
        foreach (Product product in _products)
        {
            Console.WriteLine($"{product.GetName(),-20}{product.GetID(),-15}{product.GetQuantity(),-10}");
        }
        Console.WriteLine();
    }
}