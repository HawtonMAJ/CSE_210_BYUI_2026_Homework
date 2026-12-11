using System;
public class RunningActivity : Activity
{
    private readonly int _distance;

    public RunningActivity(string date, int timeMin, int distance)
        : base(date, timeMin)
    {
        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }

    public override double GetSpeed()
    {
        return GetDistance() / GetTimeMinutes() * 60;
    }

    public override double GetPace()
    {
        return GetTimeMinutes() / GetDistance();
    }
}
