using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        OrderDictionary dict = new OrderDictionary();
        Console.WriteLine("Введите ключ для поиска (например, Order003) ");
        string inputKey = Console.ReadLine();
        dict.FindAndRemove(inputKey);
        Console.WriteLine("Элементы");
        dict.PrintAll();
        dict.ClearAll();
        Console.WriteLine();

    }
}

class OrderDictionary
{
    private Dictionary<string, string> orders = new Dictionary<string, string>()
    {
            { "Order001", "FirmA" },
            { "Order002", "FirmB" },
            { "Order003", "FirmC" },
            { "Order004", "FirmD" },
            { "Order005", "FirmE" },
            { "Order006", "FirmF" },
            { "Order007", "FirmG" },
            { "Order008", "FirmH" },
            { "Order009", "FirmI" },
            { "Order010", "FirmJ" }
    };

    public void FindAndRemove(string order)
    {
        if (orders.TryGetValue(order, out string firm))
        {
            Console.WriteLine("Значение: " + firm);
            orders.Remove(order);
        }
        else
        {
            Console.WriteLine("Фирма не найдена.");
        }
    }

    public void PrintAll()
    {
        foreach (var pair in orders)
        {
            Console.WriteLine($"{pair.Key} - {pair.Value}");
        }
    }

    public void ClearAll()
    {
        orders.Clear();
    }
}
