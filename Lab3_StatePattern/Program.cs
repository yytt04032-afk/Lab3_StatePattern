using System;
using System.Text;
using OrderProcessing.Core;

namespace OrderProcessing.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Демонстрація патерну State: Система обробки замовлень ===\n");

            // Сценарій 1: Успішний життєвий цикл замовлення
            var order1 = new Order("ORD-1001");
            Console.WriteLine($"Початковий стан: {order1.CurrentState.StateName}");
            Console.WriteLine(order1.Deliver()); // Заборонена дія
            Console.WriteLine(order1.Ship());    // Перехід: Очікує -> Відправлено
            Console.WriteLine(order1.Cancel());  // Заборонена дія
            Console.WriteLine(order1.Deliver()); // Перехід: Відправлено -> Доставлено

            Console.WriteLine("\nІсторія ORD-1001:");
            foreach (var record in order1.History)
                Console.WriteLine($" - {record}");

            Console.WriteLine("\n--------------------------------------------------\n");

            // Сценарій 2: Скасування замовлення
            var order2 = new Order("ORD-1002");
            Console.WriteLine(order2.Cancel());  // Перехід: Очікує -> Скасовано
            Console.WriteLine(order2.Ship());    // Заборонена дія

            Console.WriteLine("\nІсторія ORD-1002:");
            foreach (var record in order2.History)
                Console.WriteLine($" - {record}");
        }
    }
}