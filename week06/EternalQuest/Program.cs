using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    private const int _projectWeeks = 12;
    private static readonly List<Goal> _goals = new List<Goal>();
    private static int _score;

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine($"\nYou have {_score} points.");
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");

            int choice = ReadInt("Select a choice from the menu: ", 1, 6);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    CreateGoal();
                    break;
                case 2:
                    ListGoals();
                    break;
                case 3:
                    SaveGoals();
                    break;
                case 4:
                    LoadGoals();
                    break;
                case 5:
                    RecordEvent();
                    break;
                case 6:
                    running = false;
                    break;
            }
        }
    }

    // Creativity: exercise uses an EternalGoal with one point per workout and a six-point bonus after six days.
    // A project uses a ChecklistGoal with one milestone per week for twelve weeks.
    private static void CreateGoal()
    {
        Console.WriteLine("Goal types:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        int type = ReadInt("Which type of goal would you like to create? ", 1, 3);
        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");

        switch (type)
        {
            case 1:
                int simplePoints = ReadInt("How many points are associated with this goal? ", 1, int.MaxValue);
                _goals.Add(new SimpleGoal(name, description, simplePoints));
                break;
            case 2:
                if (ReadYesNo("Is this your daily exercise goal? (y/n): "))
                {
                    _goals.Add(new EternalGoal(name, description, 1, 6, 6));
                    Console.WriteLine("This Eternal Goal awards 1 point per day, with a 6-point bonus after six exercise days in one week.");
                }
                else
                {
                    int eternalPoints = ReadInt("How many points are awarded each time? ", 1, int.MaxValue);
                    _goals.Add(new EternalGoal(name, description, eternalPoints));
                }

                break;
            case 3:
                if (ReadYesNo("Is this your 12-week programming project? (y/n): "))
                {
                    int projectPoints = ReadInt("How many points are awarded for each weekly milestone? ", 1, int.MaxValue);
                    int projectBonus = ReadInt("How many bonus points are awarded when all milestones are complete? ", 0, int.MaxValue);
                    DateTime startDate = DateTime.Today;
                    DateTime dueDate = startDate.AddDays(_projectWeeks * 7 - 1);
                    _goals.Add(new ChecklistGoal(
                        name,
                        description,
                        projectPoints,
                        projectBonus,
                        _projectWeeks,
                        0,
                        startDate,
                        -1));
                    Console.WriteLine($"This Checklist Goal has one milestone per week for {_projectWeeks} weeks, ending {dueDate:dd MMM yyyy}.");
                }
                else
                {
                    int checklistPoints = ReadInt("How many points are awarded each time? ", 1, int.MaxValue);
                    int target = ReadInt("How many times must this goal be completed? ", 1, int.MaxValue);
                    int bonus = ReadInt("How many bonus points are awarded when it is complete? ", 0, int.MaxValue);
                    _goals.Add(new ChecklistGoal(name, description, checklistPoints, bonus, target));
                }

                break;
        }

        Console.WriteLine("Goal created.");
    }

    private static void ListGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created or loaded.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetStatus()}");
        }
    }

    private static void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create or load a goal before recording an event.");
            return;
        }

        ListGoals();
        int goalNumber = ReadInt("Which goal did you accomplish? ", 1, _goals.Count);
        Goal goal = _goals[goalNumber - 1];
        int earnedPoints = goal.RecordEvent(DateTime.Today);

        if (earnedPoints == 0)
        {
            Console.WriteLine("No points were awarded. This goal may already be complete, already recorded for this day or week, or outside its allowed time.");
            return;
        }

        _score += earnedPoints;
        Console.WriteLine($"Congratulations! You earned {earnedPoints} points.");
        Console.WriteLine($"You now have {_score} points.");
    }

    private static void SaveGoals()
    {
        string fileName = ReadFileName("What is the filename for the goal file? ");
        string filePath = GetGoalFilePath(fileName);
        List<string> lines = new List<string> { _score.ToString() };

        foreach (Goal goal in _goals)
        {
            lines.Add(goal.GetStringRepresentation());
        }

        File.WriteAllLines(filePath, lines);
        Console.WriteLine($"Goals saved to {fileName} in the EternalQuest directory.");
    }

    private static void LoadGoals()
    {
        string fileName = ReadFileName("What is the filename for the goal file? ");
        string filePath = GetGoalFilePath(fileName);

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Could not find {fileName} in the EternalQuest directory.");
            return;
        }

        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0 || !int.TryParse(lines[0], out int loadedScore) || loadedScore < 0)
        {
            Console.WriteLine("The first line must contain a non-negative total score. Goals were not loaded.");
            return;
        }

        List<Goal> loadedGoals = new List<Goal>();
        for (int i = 1; i < lines.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(lines[i]))
            {
                if (!GoalSerialization.TryParse(lines[i], out Goal goal, out string error))
                {
                    Console.WriteLine($"Invalid goal on line {i + 1}: {error} Goals were not loaded.");
                    return;
                }

                loadedGoals.Add(goal);
            }
        }

        _goals.Clear();
        _goals.AddRange(loadedGoals);
        _score = loadedScore;
        Console.WriteLine($"Goals loaded from {fileName} in the EternalQuest directory.");
    }

    private static int ReadInt(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out int value) && value >= minimum && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"Enter a whole number between {minimum} and {maximum}.");
        }
    }

    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input) && input.IndexOf(',') < 0)
            {
                return input.Trim();
            }

            Console.WriteLine("Enter text without commas; commas separate fields in the saved goal file.");
        }
    }

    private static string ReadFileName(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string fileName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                fileName = fileName.Trim();
                if (Path.GetFileName(fileName) == fileName)
                {
                    return fileName;
                }
            }

            Console.WriteLine("Enter only a filename, such as goals.txt.");
        }
    }

    private static string GetGoalFilePath(string fileName)
    {
        string eternalQuestDirectory = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        return Path.Combine(eternalQuestDirectory, fileName);
    }

    private static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string answer = Console.ReadLine();

            if (string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(answer, "yes", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(answer, "n", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(answer, "no", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            Console.WriteLine("Enter y or n.");
        }
    }
}
