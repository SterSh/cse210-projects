public class Run : Activity
{

    private double _distance;

    private const string Name = "Running";
    public Run(string date, int duration, double distance) : base(Name, date, duration)
    {
        _distance = distance;
    }

    public override double Distance()
    {
        return _distance;
    }
    public override double Speed()
    {
        return _distance / GetDuration() * 60;
    }
    public override double Pace()
    {
        return 60 / Speed();
    }

}