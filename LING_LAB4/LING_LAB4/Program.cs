using System;
using System.Collections.Generic;
using System.Linq;

class Order
{
    public string Name { get; set; }
    public string Address { get; set; }
    public string ProductCode { get; set; }
    public int OrderId { get; set; }
}

class Program
{
    static void Main()
    {
        // 🔹 Sample order list
        List<Order> orders = new List<Order>
        {
            new Order { Name = "Batman", Address = "Kathmandu", ProductCode = "P01", OrderId = 101 },
            new Order { Name = "Wonder Women", Address = "Pokhara", ProductCode = "P02", OrderId = 102 },
            new Order { Name = "Flash", Address = "Kathmandu", ProductCode = "P01", OrderId = 103 },
            new Order { Name = "Hawkeye", Address = "Lalitpur", ProductCode = "P03", OrderId = 104 },
            new Order { Name = "Zoro", Address = "Pokhara", ProductCode = "P02", OrderId = 105 },
            new Order { Name = "Law", Address = "Kathmandu", ProductCode = "P01", OrderId = 106 }
        };

        // 🔹 Filter by OrderId
        int searchId = 103;
        var filterOrder = orders.Where(o => o.OrderId == searchId).ToList();
        Console.WriteLine("Filter by OrderID=103:");
        foreach (var o in filterOrder)
            Console.WriteLine($"{o.Name}, {o.Address}, {o.ProductCode}, {o.OrderId}");

        // (a) Find product with maximum number of orders
        var maxProduct = orders
            .GroupBy(o => o.ProductCode)
            .Select(g => new { Product = g.Key, Count = g.Count() })
            .OrderByDescending(g => g.Count)
            .FirstOrDefault();

        Console.WriteLine($"\n(a) Product with max orders: {maxProduct.Product} ({maxProduct.Count} orders)");

        // (b) Find number of users per location
        Console.WriteLine("\n(b) Users per location:");
        var locationCount = orders.GroupBy(o => o.Address)
                                  .Select(g => new { Location = g.Key, Count = g.Count() });
        foreach (var loc in locationCount)
            Console.WriteLine($"{loc.Location}: {loc.Count}");

        // (c) People with 'a' in name who ordered the first product
        string firstProduct = orders[0].ProductCode;
        var peopleWithA = orders.Where(o => o.ProductCode == firstProduct && o.Name.ToLower().Contains("a"))
                                .Select(o => o.Name)
                                .ToList();

        Console.WriteLine("\n(c) People with 'a' who ordered first product:");
        foreach (var p in peopleWithA)
            Console.WriteLine(p);
    }
}
