using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>
        {
            new RunningActivity("2026-12-01", 30, 3),
            new SwimmingActivity("2026-12-03", 40, 30),
            new BikeActivity("2026-12-05", 60, 15)
        };

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.MakeSummary());
        }
    }
}