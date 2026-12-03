public class OutdoorGathering : Event
{
    private string _weatherReport;

    public OutdoorGathering(string title, string description, string date, string time, Address address, string weatherReport): base(title, description, date, time, address)
    {
        _weatherReport = weatherReport;
    }

    public void FullDetails()
    {
        Console.WriteLine("Outdoor Gathering: ");
        StandardDetails();
        Console.WriteLine(_weatherReport);
    }

    public void ShortDescription()
    {
        Console.WriteLine($"Outdoor Gathering: {GetTitle()} -- {GetDate()}");
    }
    
}
