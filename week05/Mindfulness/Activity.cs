using System;
using System.Threading;

public abstract class Activity
{
    private readonly string _activityName;
    private readonly string _description;
    private int _durationSeconds;

    protected Activity(string activityName, string description)
    {
        _activityName = activityName;
        _description = description;
    }

    protected int DurationSeconds
    {
        get { return _durationSeconds; }
    }

    public abstract void Run();

    protected void DisplayStartingMessage()
    {
        Console.WriteLine();
        Console.WriteLine($"Welcome to the {_activityName}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out _durationSeconds) && _durationSeconds > 0)
            {
                break;
            }

            Console.WriteLine("Please enter a whole number greater than zero.");
        }

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    protected void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!");
        ShowSpinner(2);
        Console.WriteLine(
            $"You have completed the {_activityName} for {_durationSeconds} seconds."
        );
        ShowSpinner(2);
    }

    protected void ShowSpinner(int seconds)
    {
        char[] spinner = { '|', '/', '-', '\\' };
        DateTime endTime = DateTime.UtcNow.AddSeconds(seconds);
        int spinnerIndex = 0;

        while (DateTime.UtcNow < endTime)
        {
            Console.Write(spinner[spinnerIndex]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            spinnerIndex = (spinnerIndex + 1) % spinner.Length;
        }

        Console.WriteLine();
    }

    protected void ShowCountdown(int seconds)
    {
        for (int remaining = seconds; remaining > 0; remaining--)
        {
            Console.Write(remaining);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }

        Console.WriteLine();
    }

    protected static int GetSecondsRemaining(DateTime endTime)
    {
        return Math.Max(0, (int)Math.Ceiling((endTime - DateTime.UtcNow).TotalSeconds));
    }
}
