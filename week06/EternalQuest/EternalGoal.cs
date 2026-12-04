public class EternalGoal : Goal
{

    public EternalGoal(string name, string description, int points) : base(name, description, points)
    {

    }
    public override void RecordEvent()
    {

    }
    public override bool IsComplete()
    {
        return false;
    }
    public override string GetStringRepresentation()
    {
        string seperator = "|";
        string type = "EternalGoal:";

        string stringRepresentation = type + GetName() + seperator + GetDescription() + seperator + GetPoints();

        return stringRepresentation;
    }
}