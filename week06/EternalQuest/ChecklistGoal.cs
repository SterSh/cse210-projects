public class ChecklistGoal : Goal
{
    private int _ammountComplete;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus) : base(name, description, points)
    {
        _ammountComplete = 0;
        _target = target;
        _bonus = bonus;

    }
    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountComplete) : base(name, description, points)
    {
        _ammountComplete = amountComplete;
        _target = target;
        _bonus = bonus;

    }
    public override void RecordEvent()
    {
        if (!IsComplete())
        {
            _ammountComplete += 1;

        }
    }
    public override bool IsComplete()
    {
        if (_ammountComplete == _target)
        {
            return true;
        }
        return false;
    }
    public override string GetStringRepresentation()
    {
        string seperator = "|";
        string type = "ChecklistGoal:";

        string stringRepresentation = type + GetName() + seperator + GetDescription() + seperator + base.GetPoints() + seperator + _bonus + seperator + _target + seperator + _ammountComplete;

        return stringRepresentation;

    }
    public override string GetDetailsString()
    {
        string baseDetails = base.GetDetailsString();
        string checklistDetails = " -- Currently completed: " + _ammountComplete + "/" + _target;

        return baseDetails + checklistDetails;
    }

    public override int GetPoints()
    {
        if (IsComplete())
        {
            return base.GetPoints() + _bonus;
        }
        return base.GetPoints();

    }
}