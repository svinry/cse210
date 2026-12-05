using System;
using System.Collections.Generic;

public class GratitudeActivity : Activity
{
    private static readonly string[] PromptSet =
    {
        "Think of someone who has supported you.",
        "Notice a small moment from today that you appreciate.",
        "Consider a skill or ability you are grateful to have.",
        "Think of a place where you feel comfortable or at peace.",
        "Recall something useful or beautiful that you often take for granted."
    };

    private readonly List<string> _unusedPrompts;
    private readonly Random _random;

    public GratitudeActivity()
        : base(
            "Gratitude Activity",
            "This activity will help you slow down and notice people, moments, and parts of daily life that you appreciate."
        )
    {
        _unusedPrompts = new List<string>(PromptSet);
        _random = new Random();
    }

    public override void Run()
    {
        DisplayStartingMessage();
        DateTime endTime = DateTime.UtcNow.AddSeconds(DurationSeconds);

        while (GetSecondsRemaining(endTime) > 0)
        {
            string prompt = GetNextPrompt();
            Console.WriteLine(prompt);
            Console.WriteLine("Take a quiet moment to think about why you appreciate it.");
            ShowSpinner(Math.Min(6, GetSecondsRemaining(endTime)));
        }

        DisplayEndingMessage();
    }

    private string GetNextPrompt()
    {
        if (_unusedPrompts.Count == 0)
        {
            _unusedPrompts.AddRange(PromptSet);
        }

        int promptIndex = _random.Next(_unusedPrompts.Count);
        string prompt = _unusedPrompts[promptIndex];
        _unusedPrompts.RemoveAt(promptIndex);
        return prompt;
    }
}
