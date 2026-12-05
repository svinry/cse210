// Creativity addition: the Gratitude Activity is an extra activity, and its prompts do not repeat until the set is used.
using System;

public class Program
{
    public static void Main(string[] args)
    {
        bool keepRunning = true;

        while (keepRunning)
        {
            Console.WriteLine("Mindfulness Program");
            Console.WriteLine();
            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Reflection Activity");
            Console.WriteLine("3. Listing Activity");
            Console.WriteLine("4. Gratitude Activity");
            Console.WriteLine("5. Quit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();
            Activity activity = null;

            switch (choice)
            {
                case "1":
                    activity = new BreathingActivity();
                    break;
                case "2":
                    activity = new ReflectingActivity();
                    break;
                case "3":
                    activity = new ListingActivity();
                    break;
                case "4":
                    activity = new GratitudeActivity();
                    break;
                case "5":
                    keepRunning = false;
                    continue;
                default:
                    Console.WriteLine("Please choose an option from 1 to 5.");
                    Console.WriteLine("Press Enter to return to the menu.");
                    Console.ReadLine();
                    continue;
            }

            activity.Run();
            Console.WriteLine();
            Console.WriteLine("Press Enter to return to the menu.");
            Console.ReadLine();
        }

        Console.WriteLine("Thank you for taking time to be mindful.");
    }
}
