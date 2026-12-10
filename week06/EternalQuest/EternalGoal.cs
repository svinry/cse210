using System;
using System.Globalization;

public class EternalGoal : Goal
{
    private int _weeklyBonus;
    private int _weeklyTarget;
    private int _completedThisWeek;
    private DateTime? _weekStart;
    private DateTime? _lastRecordedDate;

    public EternalGoal(
        string name,
        string description,
        int points,
        int weeklyBonus = 0,
        int weeklyTarget = 0,
        int completedThisWeek = 0,
        DateTime? weekStart = null,
        DateTime? lastRecordedDate = null)
        : base(name, description, points)
    {
        _weeklyBonus = weeklyBonus;
        _weeklyTarget = weeklyTarget;
        _completedThisWeek = completedThisWeek;
        _weekStart = weekStart?.Date;
        _lastRecordedDate = lastRecordedDate?.Date;
    }

    public override int RecordEvent(DateTime eventDate)
    {
        if (_weeklyTarget > 0)
        {
            DateTime date = eventDate.Date;
            DateTime currentWeek = GetWeekStart(date);

            if (_lastRecordedDate == date)
            {
                return 0;
            }

            if (_weekStart != currentWeek)
            {
                _weekStart = currentWeek;
                _completedThisWeek = 0;
            }

            if (_completedThisWeek >= _weeklyTarget)
            {
                return 0;
            }

            _lastRecordedDate = date;
            _completedThisWeek++;
            return GetPoints() + (_completedThisWeek == _weeklyTarget ? _weeklyBonus : 0);
        }

        return GetPoints();
    }

    public override string GetStatus()
    {
        if (_weeklyTarget > 0)
        {
            int completedThisWeek = _weekStart == GetWeekStart(DateTime.Today) ? _completedThisWeek : 0;
            return $"[ ] {GetName()} (Eternal) -- This week: {completedThisWeek}/{_weeklyTarget} days";
        }

        return $"[ ] {GetName()} (Eternal)";
    }

    public override string GetStringRepresentation()
    {
        if (_weeklyTarget > 0)
        {
            string weekStart = _weekStart.HasValue
                ? _weekStart.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                : "-";
            string lastRecordedDate = _lastRecordedDate.HasValue
                ? _lastRecordedDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                : "-";

            return $"EternalGoal:{GetBaseStringRepresentation()},{_weeklyTarget},{_weeklyBonus}," +
                $"{_completedThisWeek},{weekStart},{lastRecordedDate}";
        }

        return $"EternalGoal:{GetBaseStringRepresentation()}";
    }

    private static DateTime GetWeekStart(DateTime date)
    {
        int daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;
        return date.Date.AddDays(-daysSinceMonday);
    }
}
