using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("123 Maple Street", "Provo", "Utah", "U.S.A.");
        Customer customer1 = new Customer("Jordan Lee", address1);
        List<Product> products1 = new List<Product>
        {
            new Product("Notebook", 101, 3.50, 2),
            new Product("Pen Set", 102, 5.25, 1),
            new Product("Backpack", 103, 28.00, 1)
        };
        Order order1 = new Order(customer1, products1);

        Address address2 = new Address("456 Oak Avenue", "Boise", "Idaho", "U.S.A.");
        Customer customer2 = new Customer("Taylor Morgan", address2);
        List<Product> products2 = new List<Product>
        {
            new Product("Water Bottle", 201, 12.00, 2),
            new Product("Desk Lamp", 202, 19.99, 1),
            new Product("Pencil Pack", 203, 2.75, 3)
        };
        Order order2 = new Order(customer2, products2);

        DisplayOrder(order1, "Order 1");
        DisplayOrder(order2, "Order 2");
    }

    static void DisplayOrder(Order order, string orderName)
    {
        Console.WriteLine($"--- {orderName} ---");
        Console.WriteLine("Packing label:");
        Console.WriteLine(order.MakePackLabel());
        Console.WriteLine("Shipping label:");
        Console.WriteLine(order.MakeShipLabel());
        Console.WriteLine($"Total price: ${order.CalcCost():F2}");
        Console.WriteLine();
    }
}