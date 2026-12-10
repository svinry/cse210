using System;

public abstract class Activity
{
    private DateTime _date;
    private int _length;

    public Activity(DateTime date, int length)
    {
        _date = date;
        _length = length;
    }

    protected int GetLength()
    {
        return _length;
    }

    protected abstract string GetActivityName();

    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public string GetSummary()
    {
        return $"{_date:dd MMM yyyy} {GetActivityName()} ({_length} min)- " +
            $"Distance {GetDistance():F1} km, Speed: {GetSpeed():F1} kph, " +
            $"Pace: {GetPace():F1} min per km";
    }
}
