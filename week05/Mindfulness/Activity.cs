class Activity
{
    private string _name;
    private string _description;
    private int _activityDuration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public void DisplayStartingMessage()
    {
        Console.WriteLine($"welcome to the {_name}");
        Console.WriteLine(_description);
        Console.Write("How long, in seconds would you like for your session to be: ");
        int.TryParse(Console.ReadLine(), out _activityDuration);

        Console.Clear();

        Console.WriteLine("Get ready...");

        ShowSpinner(3);

    }

    public void DisplayEndingMessage()
    {

        Console.WriteLine("\nWell Done!");
        ShowSpinner(4);

        Console.WriteLine($"\nYou have completed {_activityDuration} seconds of the {_name}");
        ShowSpinner(4);
    }

    public void ShowSpinner(int seconds)
    {

        List<string> elements = new List<string> { "|", "/", "-", "\\", "|", "/", "-", "\\" };

        DateTime startTime = DateTime.Now;
        DateTime futureTime = startTime.AddSeconds(seconds);

        DateTime currentTime = DateTime.Now;

        while (currentTime < futureTime)
        {
            foreach (string element in elements)
            {
                Console.Write(element);

                Thread.Sleep(250);

                Console.Write("\b \b");

            }
            currentTime = DateTime.Now;
        }



    }

    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);

            Thread.Sleep(1000);

            Console.Write("\b \b");

        }
    }

    public int GetActivityDuration()
    {
        return _activityDuration;
    }

}
