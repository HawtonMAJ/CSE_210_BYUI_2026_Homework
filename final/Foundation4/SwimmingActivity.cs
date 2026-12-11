using System;
public class SwimmingActivity : Activity
{
    private const double MilesPerMeter = 0.000621371;
    private const int MetersPerLap = 50;

    private readonly int _laps;

    public SwimmingActivity(string date, int timeMin, int laps)
        : base(date, timeMin)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * MetersPerLap * MilesPerMeter;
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
