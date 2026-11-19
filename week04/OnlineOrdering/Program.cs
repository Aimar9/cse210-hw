using System;
using System.Net.Sockets;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the OnlineOrdering Project.");

        Address address1 = new Address("526 Main St", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("Lorens Gwen", address1);
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Backpack", "A100", 24.50, 2));
        order1.AddProduct(new Product("Water Bottle", "B200", 7.00, 3));
        order1.AddProduct(new Product("Notebook", "C300", 4.00, 4));

        Address address2 = new Address("37 Lima Ave", "Lima", "Lima", "Perú");
        Customer customer2 = new Customer("Thomas Stuart", address2);
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Headphones", "D400", 42.00, 1));
        order2.AddProduct(new Product("Phone Case", "E500", 12.75, 2));

        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order1.GetTotalCost()}");
        Console.WriteLine();
        
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order2.GetTotalCost()}");

    }
}