public class Swimming : BaseActivity
{
    private int _numberOfLaps;
    public void SetNumberOfLaps(int numberoflaps)
    {
        _numberOfLaps = numberoflaps;
    }

    public override double GetDistance()
    {
        return _numberOfLaps * 50 / 1000 *0.62;
    }

    public override double GetSpeed()
    {
        return (GetDistance() / _duration) * 60;
    }

    public override double GetPace()
    {
        return _duration / GetDistance();
    }

    public override string GetSummary()
    {
        return $"{_date} Swimming ({_duration} min): Number of Laps: {_numberOfLaps}, Distance {GetDistance()} miles, Speed {GetSpeed():F1} mph, Pace: {GetPace():F1} min per mile";
    }
}
