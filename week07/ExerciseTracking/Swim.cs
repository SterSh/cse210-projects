public class Swim : Activity
{
    private double _laps;

    private const string Name = "Swimming";
    public Swim(string date, int duration, double laps) : base(Name, date, duration)
    {
        _laps = laps;
    }

    public override double Distance()
    {
        return _laps * 50 / 1000 * 0.62;
    }
    public override double Speed()
    {
        return Distance() / GetDuration() * 60;
    }
    public override double Pace()
    {
        return 60 / Speed();
    }
}