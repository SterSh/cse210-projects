using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        List<Activity> activities = new List<Activity>();

        Run run = new Run("Nov 12 2026", 45, 5);
        Swim swim = new Swim("Nov 13 2026", 30, 12);
        StationaryBike bike = new StationaryBike("Nov 14 2026", 60, 12);

        activities.Add(run);
        activities.Add(swim);
        activities.Add(bike);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary() + "\n");
        }
    }
}