using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing."
        )
    {
    }

    public override void Run()
    {
        DisplayStartingMessage();
        DateTime endTime = DateTime.UtcNow.AddSeconds(DurationSeconds);

        while (GetSecondsRemaining(endTime) > 0)
        {
            Console.Write("Breathe in...");
            ShowCountdown(Math.Min(4, GetSecondsRemaining(endTime)));

            if (GetSecondsRemaining(endTime) <= 0)
            {
                break;
            }

            Console.Write("Breathe out...");
            ShowCountdown(Math.Min(4, GetSecondsRemaining(endTime)));
        }

        DisplayEndingMessage();
    }
}
