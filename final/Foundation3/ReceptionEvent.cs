using System;
public class ReceptionEvent : Event
{
    private string _register;

    public ReceptionEvent(string title, string description, string date, string time, Address address, string register)
        : base(title, description, date, time, address)
    {
        _register = register;
    }

    public override void DisplayFull()
    {
        base.DisplayFull();
        Console.WriteLine($"Registration email: {_register}");
    }
}