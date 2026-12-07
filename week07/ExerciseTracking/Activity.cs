public abstract class Activity
{
    private string _name;
    private string _date;
    private int _duration;

    public Activity(string name, string date, int duration)
    {
        _name = name;
        _date = date;
        _duration = duration;
    }
    public abstract double Distance();

    public abstract double Speed();

    public abstract double Pace();

    protected int GetDuration()
    {
        return _duration;
    }

    public string GetSummary()
    {
        string output = $"{_date} {_name} ({_duration} min): Distance: {Distance():F1} miles, Speed: {Speed():F1} mph, Pace: {Pace():F1} min per mile";
        return output;
    }
}