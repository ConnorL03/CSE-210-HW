public class Lecture : Event
{
    public Lecture(string title, string description, string date, string time, Address address, string speaker, int maxOccupancy): base(title, description, date, time, address)
    {
        _speaker = speaker;
        _maxOcupancy = maxOccupancy;
    }

	private string _speaker;
	private int _maxOcupancy;
    public void FullDetails()
    {
        Console.WriteLine("Lecture Event: ");
        Console.WriteLine($"Speaker: {_speaker}");
        StandardDetails();
        Console.WriteLine($"Maximum Occupancy: {_maxOcupancy}");
    }
    public void ShortDescription()
    {
        Console.WriteLine($"Lecture Event: {GetTitle()} -- {GetDate()}");
    }
}
