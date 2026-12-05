using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

public class ListingActivity : Activity
{
    private static readonly string[] Prompts =
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt peace or inspiration recently?",
        "Who are some of your personal heroes?"
    };

    private readonly List<string> _items = new List<string>();

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area."
        )
    {
    }

    public override void Run()
    {
        _items.Clear();
        DisplayStartingMessage();

        Random random = new Random();
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine($"--- {Prompts[random.Next(Prompts.Length)]} ---");
        Console.WriteLine();
        Console.WriteLine("You may begin in:");
        ShowCountdown(5);
        Console.WriteLine("Start listing items. Press Enter after each item.");

        DateTime endTime = DateTime.UtcNow.AddSeconds(DurationSeconds);
        CollectItemsUntil(endTime);

        Console.WriteLine();
        Console.WriteLine($"You listed {_items.Count} items.");
        DisplayEndingMessage();
    }

    private void CollectItemsUntil(DateTime endTime)
    {
        StringBuilder currentItem = new StringBuilder();

        while (DateTime.UtcNow < endTime)
        {
            if (!Console.KeyAvailable)
            {
                Thread.Sleep(50);
                continue;
            }

            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                SaveCurrentItem(currentItem);
                Console.WriteLine();
            }
            else if (key.Key == ConsoleKey.Backspace && currentItem.Length > 0)
            {
                currentItem.Length--;
                Console.Write("\b \b");
            }
            else if (key.Key == ConsoleKey.Escape)
            {
                break;
            }
            else if (!char.IsControl(key.KeyChar))
            {
                currentItem.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }

        SaveCurrentItem(currentItem);
    }

    private void SaveCurrentItem(StringBuilder currentItem)
    {
        string item = currentItem.ToString().Trim();
        if (item.Length > 0)
        {
            _items.Add(item);
            currentItem.Clear();
        }
    }
}
