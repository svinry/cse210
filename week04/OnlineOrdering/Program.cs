using System;
using System.Collections.Generic;
using System.Globalization;

public class Program
{
    public static void Main(string[] args)
    {
        Address usaAddress = new Address(
            "123 Maple Street",
            "Provo",
            "Utah",
            "USA"
        );
        Customer usaCustomer = new Customer("Avery Johnson", usaAddress);
        Order usaOrder = new Order(usaCustomer);
        usaOrder.AddProduct(new Product("Notebook", "NB-104", 3.50, 4));
        usaOrder.AddProduct(new Product("Pen Set", "PN-220", 5.25, 2));
        usaOrder.AddProduct(new Product("Desk Organizer", "DO-315", 12.99, 1));

        Address canadaAddress = new Address(
            "45 Cedar Avenue",
            "Vancouver",
            "British Columbia",
            "Canada"
        );
        Customer canadaCustomer = new Customer("Morgan Chen", canadaAddress);
        Order canadaOrder = new Order(canadaCustomer);
        canadaOrder.AddProduct(new Product("Water Bottle", "WB-508", 18.00, 2));
        canadaOrder.AddProduct(new Product("Travel Mug", "TM-412", 14.50, 1));
        canadaOrder.AddProduct(new Product("Lunch Bag", "LB-630", 22.75, 1));

        List<Order> orders = new List<Order>
        {
            usaOrder,
            canadaOrder
        };

        int orderNumber = 1;
        foreach (Order order in orders)
        {
            Console.WriteLine($"========== Order {orderNumber} ==========");
            Console.WriteLine("PACKING LABEL");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine("SHIPPING LABEL");
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine(
                $"TOTAL: {order.CalculateTotalCost().ToString("C", CultureInfo.GetCultureInfo("en-US"))}"
            );
            Console.WriteLine();
            orderNumber++;
        }
    }
}