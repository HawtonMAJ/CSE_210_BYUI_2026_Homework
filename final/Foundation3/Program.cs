using System;

class Program
{
    static void Main(string[] args)
    {
        Address lectureAddress = new Address("123 University Ave", "Rexburg", "Idaho", "USA");
        Address receptionAddress = new Address("456 Oak Street", "Rexburg", "Idaho", "USA");
        Address outdoorAddress = new Address("789 Park Road", "Idaho Falls", "Idaho", "USA");

        LectureEvent lecture = new LectureEvent(
            "Clean Code Lecture",
            "A discussion of readable and maintainable code.",
            "2026-12-18",
            "6:00 PM",
            lectureAddress,
            "Dr. Ada Smith",
            120);

        ReceptionEvent reception = new ReceptionEvent(
            "Winter Networking Reception",
            "Meet local software professionals.",
            "2026-12-20",
            "7:30 PM",
            receptionAddress,
            "register@example.com");

        OutdoorEvent outdoor = new OutdoorEvent(
            "Campus Coding Picnic",
            "An outdoor team-building event.",
            "2026-12-22",
            "12:00 PM",
            outdoorAddress,
            "Sunny, 45 degrees");

        Console.WriteLine();
        Console.WriteLine("--- Standard details ---");
        lecture.DisplayStandard();

        Console.WriteLine();
        Console.WriteLine("--- Full details ---");
        lecture.DisplayFull();

        Console.WriteLine();
        Console.WriteLine("--- Short details ---");
        lecture.DisplayShort();

        Console.WriteLine();
        Console.WriteLine("--- Standard details ---");
        reception.DisplayStandard();

        Console.WriteLine();
        Console.WriteLine("--- Full details ---");
        reception.DisplayFull();

        Console.WriteLine();
        Console.WriteLine("--- Standard details ---");
        outdoor.DisplayStandard();

        Console.WriteLine();
        Console.WriteLine("--- Full details ---");
        outdoor.DisplayFull();

        Console.WriteLine();
        Console.WriteLine("--- Short details ---");
        outdoor.DisplayShort();

        Console.WriteLine();
        Console.WriteLine("--- Short details ---");
        reception.DisplayShort();
    }
}