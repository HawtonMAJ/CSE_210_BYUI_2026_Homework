using System;

public abstract class Activity
{
    private readonly string _date;
    private readonly int _timeMin;

    protected Activity(string date, int timeMin)
    {
        _date = date;
        _timeMin = timeMin;
    }

    protected int GetTimeMinutes()
    {
        return _timeMin;
    }

    public virtual double GetDistance()
    {
        return 0;
    }

    public virtual double GetSpeed()
    {
        return 0;
    }

    public virtual double GetPace()
    {
        return 0;
    }

    public string MakeSummary()
    {
        string activityType = GetType().Name.Replace("Activity", "");
        return $"{activityType} ({_date}): Distance {GetDistance():F2} miles, Speed {GetSpeed():F2} mph, Pace {GetPace():F2} min per mile";
    }

    public virtual void Display()
    {
        Console.WriteLine(MakeSummary());
    }
}
