
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== AI Memory Demonstration ===");

        // Reactive system
        Console.WriteLine("\n1. Reactive System");

        string question = "Where is my order?";

        Console.WriteLine($"Question: {question}");
        Console.WriteLine("Response: Please provide your order number.");

        // Limited-context system
        Console.WriteLine("\n2. Limited-Context System");

        string previousMessage = "My order number is 1001";

        string currentMessage = "Where is my order?";

        string orderNumber = ExtractOrderNumber(previousMessage);

        Console.WriteLine($"Previous message: {previousMessage}");
        Console.WriteLine($"Current message: {currentMessage}");

        if (!string.IsNullOrEmpty(orderNumber))
        {
            Console.WriteLine(
                $"Response: Checking order {orderNumber}.");
        }
    }

    static string ExtractOrderNumber(string message)
    {
        string[] words = message.Split(' ');

        foreach (string word in words)
        {
            if (int.TryParse(word, out _))
            {
                return word;
            }
        }

        return string.Empty;
    }
}
