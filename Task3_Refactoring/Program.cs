using System;

public class ReceiptPrinter
{
    private void PrintHeader()
    {
        Console.WriteLine("=== ЧЕК ===");
        Console.WriteLine("Дата: " +
            DateTime.Now.ToString("dd.MM.yyyy"));
    }

    private void PrintItem(string name, int quantity)
    {
        Console.WriteLine($"{name} x{quantity}");
    }

    private void PrintFooter(decimal sum, string message)
    {
        Console.WriteLine("Разом: " + sum);
        Console.WriteLine(message);
    }

    public void PrintCustomerOrder(Order order)
    {
        PrintHeader();
        decimal sum = 0;
        foreach (var item in order.Items)
        {
            sum += item.Price * item.Qty;
            PrintItem(item.Name, item.Qty);
        }
        PrintFooter(sum, "Дякуємо за покупку!");
    }

    public void PrintSupplyOrder(SupplyOrder order)
    {
        PrintHeader();
        decimal sum = 0;
        foreach (var line in order.Lines)
        {
            sum += line.Cost * line.Amount;
            PrintItem(line.Title, line.Amount);
        }
        PrintFooter(sum, "Дякуємо за спiвпрацю!");
    }
}

public class OrderItem
{
    public string Name = "";
    public decimal Price;
    public int Qty;
}
public class Order
{
    public OrderItem[] Items = Array.Empty<OrderItem>();
}
public class SupplyLine
{
    public string Title = "";
    public decimal Cost;
    public int Amount;
}
public class SupplyOrder
{
    public SupplyLine[] Lines = Array.Empty<SupplyLine>();
}

class Program
{
    static void Main()
    {
        Order order = new Order
        {
            Items = new OrderItem[]
            {
                new OrderItem { Name = "Хлiб", Price = 40, Qty = 2 },
                new OrderItem { Name = "Молоко", Price = 65, Qty = 1 }
            }
        };
        SupplyOrder supply = new SupplyOrder
        {
            Lines = new SupplyLine[]
            {
                new SupplyLine { Title = "Кава", Cost = 200, Amount = 5 }
            }
        };
        ReceiptPrinter printer = new ReceiptPrinter();
        printer.PrintCustomerOrder(order);
        Console.WriteLine();
        printer.PrintSupplyOrder(supply);
    }
}
