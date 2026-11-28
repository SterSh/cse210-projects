class ListingActivity : Activity
{
    private List<string> _prompts = new List<string>();
    private int _count;
    private Random _random = new Random();

    private const string Name = "Listing Activity";
    private const string Description = "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.";

    public ListingActivity() : base(Name, Description)
    {

        _prompts.Add("Who are people that you appreciate?");
        _prompts.Add("What are personal strengths of yours?");
        _prompts.Add("Who are people that you have helped this week?");
        _prompts.Add("When have you felt the Holy Ghost this month?");
        _prompts.Add("Who are some of your personal heroes?");

    }

    public void Run()
    {

        DisplayStartingMessage();

        string prompt = GetRandomPrompt();

        Console.WriteLine("List as many responses you can to the following prompt:");
        Console.WriteLine($" --- {prompt} ---");
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine();

        List<string> list = GetListFromUser();

        _count = list.Count;

        Console.WriteLine($"You listed {_count} items!\n");

        DisplayEndingMessage();

    }

    public string GetRandomPrompt()
    {
        int prompt = _random.Next(0, _prompts.Count);
        return _prompts[prompt];
    }
    public List<string> GetListFromUser()
    {
        List<string> list = new List<string>();

        int duration = GetActivityDuration();

        DateTime startTime = DateTime.Now;
        DateTime futureTime = startTime.AddSeconds(duration);

        DateTime currentTime = DateTime.Now;


        while (currentTime < futureTime)
        {
            Console.Write("> ");
            string input = Console.ReadLine();

            list.Add(input);

            currentTime = DateTime.Now;
        }

        return list;
    }




}