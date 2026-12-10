using System;
using System.Globalization;

public static class GoalSerialization
{
    public static bool TryParse(string line, out Goal goal, out string error)
    {
        goal = null;
        error = "";

        if (string.IsNullOrWhiteSpace(line))
        {
            error = "The goal line is empty.";
            return false;
        }

        int separator = line.IndexOf(':');
        if (separator <= 0 || separator == line.Length - 1)
        {
            error = "Expected a goal type followed by ':' and its fields.";
            return false;
        }

        string goalType = line.Substring(0, separator);
        string[] fields = line.Substring(separator + 1).Split(',');

        switch (goalType)
        {
            case "SimpleGoal":
                if (fields.Length != 4 ||
                    !HasValidText(fields[0]) ||
                    !HasValidText(fields[1]) ||
                    !TryParseInt(fields[2], 1, int.MaxValue, out int simplePoints) ||
                    !bool.TryParse(fields[3], out bool isComplete))
                {
                    error = "SimpleGoal needs a name, description, positive points, and True or False.";
                    return false;
                }

                goal = new SimpleGoal(fields[0], fields[1], simplePoints, isComplete);
                return true;

            case "EternalGoal":
                if ((fields.Length != 3 && fields.Length != 8) ||
                    !HasValidText(fields[0]) ||
                    !HasValidText(fields[1]) ||
                    !TryParseInt(fields[2], 1, int.MaxValue, out int eternalPoints))
                {
                    error = "EternalGoal needs a name, description, and positive points.";
                    return false;
                }

                if (fields.Length == 3)
                {
                    goal = new EternalGoal(fields[0], fields[1], eternalPoints);
                    return true;
                }

                if (fields.Length == 8 &&
                    TryParseInt(fields[3], 1, int.MaxValue, out int weeklyTarget) &&
                    TryParseInt(fields[4], 0, int.MaxValue, out int weeklyBonus) &&
                    TryParseInt(fields[5], 0, weeklyTarget, out int completedThisWeek) &&
                    TryParseOptionalDate(fields[6], out DateTime? weekStart) &&
                    TryParseOptionalDate(fields[7], out DateTime? lastRecordedDate))
                {
                    goal = new EternalGoal(
                        fields[0],
                        fields[1],
                        eternalPoints,
                        weeklyBonus,
                        weeklyTarget,
                        completedThisWeek,
                        weekStart,
                        lastRecordedDate);
                    return true;
                }

                error = "EternalGoal exercise tracking fields are invalid.";
                return false;

            case "ChecklistGoal":
                if ((fields.Length != 6 && fields.Length != 8) ||
                    !HasValidText(fields[0]) ||
                    !HasValidText(fields[1]) ||
                    !TryParseInt(fields[2], 1, int.MaxValue, out int checklistPoints) ||
                    !TryParseInt(fields[3], 0, int.MaxValue, out int bonus) ||
                    !TryParseInt(fields[4], 1, int.MaxValue, out int target) ||
                    !TryParseInt(fields[5], 0, target, out int completed))
                {
                    error = "ChecklistGoal fields are invalid.";
                    return false;
                }

                if (fields.Length == 6)
                {
                    goal = new ChecklistGoal(fields[0], fields[1], checklistPoints, bonus, target, completed);
                    return true;
                }

                if (!TryParseDate(fields[6], out DateTime weeklyStartDate) ||
                    !TryParseInt(fields[7], -1, target - 1, out int lastCompletedWeek))
                {
                    error = "Weekly ChecklistGoal fields are invalid.";
                    return false;
                }

                goal = new ChecklistGoal(
                    fields[0],
                    fields[1],
                    checklistPoints,
                    bonus,
                    target,
                    completed,
                    weeklyStartDate,
                    lastCompletedWeek);
                return true;

            default:
                error = $"Unknown goal type '{goalType}'.";
                return false;
        }
    }

    private static bool HasValidText(string text)
    {
        return !string.IsNullOrWhiteSpace(text);
    }

    private static bool TryParseInt(string text, int minimum, int maximum, out int value)
    {
        return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value)
            && value >= minimum
            && value <= maximum;
    }

    private static bool TryParseDate(string text, out DateTime value)
    {
        return DateTime.TryParseExact(
            text,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out value);
    }

    private static bool TryParseOptionalDate(string text, out DateTime? value)
    {
        if (text == "-")
        {
            value = null;
            return true;
        }

        if (TryParseDate(text, out DateTime parsedDate))
        {
            value = parsedDate;
            return true;
        }

        value = null;
        return false;
    }
}
