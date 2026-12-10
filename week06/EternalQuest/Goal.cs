using System;

public abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;

    protected Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    protected string GetBaseStringRepresentation()
    {
        return $"{_name},{_description},{_points}";
    }

    protected string GetName()
    {
        return _name;
    }

    protected int GetPoints()
    {
        return _points;
    }

    public abstract int RecordEvent(DateTime eventDate);

    public abstract string GetStatus();

    public abstract string GetStringRepresentation();
}
