using System;
using System.Globalization;

public class ChecklistGoal : Goal
{
    private int _bonus;
    private int _targetCount;
    private int _completedCount;
    private DateTime? _weeklyStartDate;
    private int _lastCompletedWeek;

    public ChecklistGoal(
        string name,
        string description,
        int points,
        int bonus,
        int targetCount,
        int completedCount = 0,
        DateTime? weeklyStartDate = null,
        int lastCompletedWeek = -1)
        : base(name, description, points)
    {
        _bonus = bonus;
        _targetCount = targetCount;
        _completedCount = completedCount;
        _weeklyStartDate = weeklyStartDate?.Date;
        _lastCompletedWeek = lastCompletedWeek;
    }

    public override int RecordEvent(DateTime eventDate)
    {
        if (_completedCount >= _targetCount)
        {
            return 0;
        }

        if (_weeklyStartDate.HasValue)
        {
            DateTime date = eventDate.Date;
            int daysSinceStart = (date - _weeklyStartDate.Value).Days;
            int dueDay = _targetCount * 7 - 1;

            if (daysSinceStart < 0 || daysSinceStart > dueDay)
            {
                return 0;
            }

            int currentWeek = daysSinceStart / 7;
            if (currentWeek != _completedCount || currentWeek <= _lastCompletedWeek)
            {
                return 0;
            }

            _lastCompletedWeek = currentWeek;
        }

        _completedCount++;
        return GetPoints() + (_completedCount == _targetCount ? _bonus : 0);
    }

    public override string GetStatus()
    {
        string completeMark = _completedCount == _targetCount ? "X" : " ";
        string status = $"[{completeMark}] {GetName()} -- Completed {_completedCount}/{_targetCount}";

        if (_weeklyStartDate.HasValue)
        {
            DateTime dueDate = _weeklyStartDate.Value.AddDays(_targetCount * 7 - 1);
            int currentWeek = (DateTime.Today - _weeklyStartDate.Value).Days / 7 + 1;
            currentWeek = Math.Max(1, Math.Min(currentWeek, _targetCount));
            status += $", Week {currentWeek}/{_targetCount}, due {dueDate:dd MMM yyyy}";
        }

        return status;
    }

    public override string GetStringRepresentation()
    {
        string representation = $"ChecklistGoal:{GetBaseStringRepresentation()},{_bonus},{_targetCount},{_completedCount}";

        if (_weeklyStartDate.HasValue)
        {
            representation += $",{_weeklyStartDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},{_lastCompletedWeek}";
        }

        return representation;
    }
}
