using System;

public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points, bool isComplete = false)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override int RecordEvent(DateTime eventDate)
    {
        if (_isComplete)
        {
            return 0;
        }

        _isComplete = true;
        return GetPoints();
    }

    public override string GetStatus()
    {
        return $"[{(_isComplete ? "X" : " ")}] {GetName()}";
    }

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal:{GetBaseStringRepresentation()},{_isComplete}";
    }
}
