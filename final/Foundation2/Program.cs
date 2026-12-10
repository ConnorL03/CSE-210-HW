using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("123 Main Street", "Rexburg", "ID", "USA");
        bool IfUSA = address1.IfUSA();
        Customer customer1 = new Customer("Alex Smith", address1);

        Product product1 = new Product("Laptop", 100, 800.00, 1);
        Product product2 = new Product("Mouse", 200, 25.00, 2);
        Product product3 = new Product("Keyboard", 300, 75.00, 1);
        
        Order order1 = new Order(customer1);
        order1.AddProduct(product1);
        order1.AddProduct(product2);
        order1.AddProduct(product3);

        Address address2 = new Address("456 Maple Avenue", "Toronto", "Ontario", "Canada");
        Customer customer2 = new Customer("Jamie Taylor", address2);

        Product product4 = new Product("Monitor", 400, 250.00, 1);
        Product product5 = new Product("USB Cable", 500, 15.00, 3);
        Product product6 = new Product("Christmas sweater", 2398, 50.00, 1);

        Order order2 = new Order(customer2);
        order2.AddProduct(product4);
        order2.AddProduct(product5);
        order2.AddProduct(product6);

        Console.WriteLine("Online Ordering!");
        order1.GeneratePackingLabel();
        Console.WriteLine(order1.GenerateShippingLabel());
        Console.WriteLine();
        Console.WriteLine($"Total Price: \n${order1.CalculateTotal():0.00}");

        Console.WriteLine();
        Console.WriteLine("Second Order (Outside the USA)");
        order2.GeneratePackingLabel();
        Console.WriteLine(order2.GenerateShippingLabel());
        Console.WriteLine();
        Console.WriteLine($"Total Price: \n${order2.CalculateTotal():0.00}");
    }
}

