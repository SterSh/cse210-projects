using System.Drawing;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }
    public void Start()
    {
        Console.Clear();

        int menuSelection = 0;

        while (menuSelection != 6)
        {
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");

            Console.Write("Select a choice from the menu: ");
            string selection = Console.ReadLine();
            int.TryParse(selection, out menuSelection);

            if (menuSelection == 1)
            {
                CreateGoal();
            }
            else if (menuSelection == 2)
            {
                ListGoalDetails();
            }
            else if (menuSelection == 3)
            {
                SaveGoals();
            }
            else if (menuSelection == 4)
            {
                LoadGoals();
            }
            else if (menuSelection == 5)
            {
                RecordEvent();
            }
            else if (menuSelection == 6)
            {
                //do nothing and exit loop
            }
            else
            {
                Console.WriteLine("Please make a selection from the menu items");
            }

        }
    }
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points");
    }
    public void ListGoalNames()
    {
        int numGoals = _goals.Count;

        for (int i = 0; i < numGoals; i++)
        {
            Goal goal = _goals[i];
            Console.WriteLine($"{i + 1}. {goal.GetName()}");
        }
    }
    public void ListGoalDetails()
    {
        int numGoals = _goals.Count;

        for (int i = 0; i < numGoals; i++)
        {
            Goal goal = _goals[i];
            Console.WriteLine($"{i + 1}. {goal.GetDetailsString()}");
        }
    }
    public void CreateGoal()
    {
        int goalMenuSelection = 0;

        Console.WriteLine("The types of goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("What type of goal would you like to create? ");
        string goalSelection = Console.ReadLine();
        int.TryParse(goalSelection, out goalMenuSelection);

        if (goalMenuSelection == 1)
        {
            Console.Write("What is the name of your goal? ");
            string name = Console.ReadLine();
            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();
            Console.Write("What is the amount of points associated with this goal? ");
            string points = Console.ReadLine();

            SimpleGoal simpleGoal = new SimpleGoal(name, description, int.Parse(points));
            _goals.Add(simpleGoal);

        }
        else if (goalMenuSelection == 2)
        {

            Console.Write("What is the name of your goal? ");
            string name = Console.ReadLine();
            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();
            Console.Write("What is the amount of points associated with this goal? ");
            string points = Console.ReadLine();

            EternalGoal eternalGoal = new EternalGoal(name, description, int.Parse(points));
            _goals.Add(eternalGoal);

        }
        else if (goalMenuSelection == 3)
        {
            Console.Write("What is the name of your goal? ");
            string name = Console.ReadLine();
            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();
            Console.Write("What is the amount of points associated with this goal? ");
            string points = Console.ReadLine();
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            string target = Console.ReadLine();
            Console.Write("What is the bonus for accomplishing it that many times? ");
            string bonus = Console.ReadLine();

            ChecklistGoal checklistGoal = new ChecklistGoal(name, description, int.Parse(points), int.Parse(target), int.Parse(bonus));
            _goals.Add(checklistGoal);
        }
        else
        {
            Console.WriteLine("Please select from available goal types");
        }
    }
    public void RecordEvent()
    {
        Console.WriteLine("The goals are:");
        ListGoalNames();
        Console.Write("Which goal do you want to complete? ");
        string input = Console.ReadLine();
        Goal goal = _goals[int.Parse(input) - 1];

        if (!goal.IsComplete())
        {
            goal.RecordEvent();
            _score += goal.GetPoints();
        }

    }
    public void SaveGoals()
    {
        Console.WriteLine("What is the filename?");
        string file = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(file))
        {

            outputFile.WriteLine($"{_score}");
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

    }
    public void LoadGoals()
    {
        Console.WriteLine("What is the filename?");
        string file = Console.ReadLine();

        string[] lines = System.IO.File.ReadAllLines(file);

        int score = int.Parse(lines[0]);

        _score = score;

        int goalsLength = lines.Count();

        for (int i = 1; i < goalsLength; i++)
        {
            string[] parts = lines[i].Split(":", 2);
            string type = parts[0];
            string data = parts[1];

            if (type == "SimpleGoal")
            {
                string[] dataParts = data.Split("|");

                string name = dataParts[0];
                string description = dataParts[1];
                int points = int.Parse(dataParts[2]);
                bool isComplete = bool.Parse(dataParts[3]);

                SimpleGoal simpleGoal = new SimpleGoal(name, description, points, isComplete);
                _goals.Add(simpleGoal);
            }
            else if (type == "EternalGoal")
            {
                string[] dataParts = data.Split("|");

                string name = dataParts[0];
                string description = dataParts[1];
                int points = int.Parse(dataParts[2]);

                EternalGoal eternalGoal = new EternalGoal(name, description, points);
                _goals.Add(eternalGoal);
            }
            else
            {
                string[] dataParts = data.Split("|");

                string name = dataParts[0];
                string description = dataParts[1];
                int points = int.Parse(dataParts[2]);
                int bonus = int.Parse(dataParts[3]);
                int target = int.Parse(dataParts[4]);
                int amountComplete = int.Parse(dataParts[5]);

                ChecklistGoal checklistGoal = new ChecklistGoal(name, description, points, target, bonus, amountComplete);
                _goals.Add(checklistGoal);
            }

        }
    }

}