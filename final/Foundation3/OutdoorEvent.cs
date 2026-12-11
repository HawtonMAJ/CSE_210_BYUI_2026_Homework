using System;
public class OutdoorEvent : Event
{
    private string _weather;

    public OutdoorEvent(string title, string description, string date, string time, Address address, string weather)
        : base(title, description, date, time, address)
    {
        _weather = weather;
    }

    public override void DisplayFull()
    {
        base.DisplayFull();
        Console.WriteLine($"Weather forecast: {_weather}");
    }
}