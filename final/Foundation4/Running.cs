public class Running : BaseActivity
{
    private double _distance;

    public void SetDistance(int distance)
    {
        _distance = distance;
    }
    public  override double  GetSpeed()
    {
       return (_distance / _duration) * 60;
    }

    public override double GetPace()
    {
        return _duration / _distance ;
    }
    public override string GetSummary()
    {
        return $"{_date} Running ({_duration} min) - Distance {_distance:F1} miles, Speed {GetSpeed():F1} mph, Pace: {GetPace():F1} min per mile";
    }
}
