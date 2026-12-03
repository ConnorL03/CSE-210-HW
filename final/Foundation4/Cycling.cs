public class Cycling : BaseActivity
{
	private double _speed;
    public void SetSpeed(int speed)
    {
        _speed = speed;
    }

	public override double GetDistance()
	{
		return (_speed / 60) * _duration ;
	}

	public override double GetPace()
	{
		return 60 / _speed;
	}
    public override string GetSummary()
    {
        return $"{_date} Cycling ({_duration} min) Distance {GetDistance():F1} miles, Speed {_speed:F1} mph, Pace {GetPace():F1} min per mile";
    }
}
