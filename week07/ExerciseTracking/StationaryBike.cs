public class StationaryBike : Activity
{
    private double _speed;

    private const string Name = "Cycling";
    public StationaryBike(string date, int duration, double speed) : base(Name, date, duration)
    {
        _speed = speed;
    }

    public override double Distance()
    {
        return GetDuration() / (double)60 * _speed;
    }
    public override double Speed()
    {
        return _speed;
    }
    public override double Pace()
    {
        return 60 / _speed;
    }


}