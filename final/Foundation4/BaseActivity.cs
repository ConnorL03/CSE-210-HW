public class BaseActivity 
{
    protected string _date;
    protected int _duration;
    public void SetDate(string date)
    {
        _date = date;
    }
    public void SetDuration(int duration)
    {
        _duration = duration;
    }

    public virtual double GetDistance()
    {
        return 0;
    }
    public virtual double GetSpeed()
    {
        return 0;
    }
    
    public virtual double GetPace()
    {
        return 0;
    }

    public virtual string GetSummary()
    {
        return "";
    }
    
}