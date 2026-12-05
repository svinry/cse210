using System;

public class ReflectingActivity : Activity
{
    private static readonly string[] Prompts =
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    };

    private static readonly string[] Questions =
    {
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different than other times when you were not as successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?"
    };

    public ReflectingActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life."
        )
    {
    }

    public override void Run()
    {
        DisplayStartingMessage();
        DateTime endTime = DateTime.UtcNow.AddSeconds(DurationSeconds);
        Random random = new Random();

        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine($"--- {Prompts[random.Next(Prompts.Length)]} ---");
        Console.WriteLine();
        Console.WriteLine("When you are ready, reflect on each of these questions:");

        while (GetSecondsRemaining(endTime) > 0)
        {
            string question = Questions[random.Next(Questions.Length)];
            Console.Write($"> {question} ");
            ShowSpinner(Math.Min(5, GetSecondsRemaining(endTime)));
        }

        DisplayEndingMessage();
    }
}
