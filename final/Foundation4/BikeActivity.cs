using System;
public class BikeActivity : Activity
{
    private readonly int _speed;

    public BikeActivity(string date, int timeMin, int speed)
        : base(date, timeMin)
    {
        _speed = speed;
    }

    public override double GetDistance()
    {
        return _speed * GetTimeMinutes() / 60.0;
    }

    public override double GetSpeed()
    {
        return _speed;
    }

    public override double GetPace()
    {
        return 60.0 / _speed;
    }
}
