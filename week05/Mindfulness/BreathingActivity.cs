class BreathingActivity : Activity
{
    private const string Name = "Breathing Activity";
    private const string Description = "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.";
    public BreathingActivity() : base(Name, Description)
    {

    }

    public void Run()
    {
        DisplayStartingMessage();

        int duration = GetActivityDuration();

        DateTime startTime = DateTime.Now;
        DateTime futureTime = startTime.AddSeconds(duration);

        DateTime currentTime = DateTime.Now;

        int breathIn = 4;
        int breathOut = 6;

        while (currentTime < futureTime)
        {
            Console.WriteLine();
            Console.Write("Breathe in...");
            ShowCountDown(breathIn);
            Console.WriteLine();

            Console.Write("Breathe out...");
            ShowCountDown(breathOut);
            Console.WriteLine();

            currentTime = DateTime.Now;
        }

        DisplayEndingMessage();



    }
}