public class Event
{
    private string _eventTitle;
    private string _description;
    private string _date;
    private string _time;

    private Address _address;
    public Event(string eventTitle, string description, string date, string time, Address address)
    {
        _eventTitle = eventTitle;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }
    
    public void StandardDetails()
    {

        Console.WriteLine("Standard Details: ");
        Console.WriteLine($"Event Title: {_eventTitle}");
        Console.WriteLine($"Description: {_description}");
        Console.WriteLine($"Date: {_date}");
        Console.WriteLine($"Time: {_time}");
        Console.WriteLine($"Address: {_address.GetAddress()}");
    }


    
    public string GetDate()
    {
        return _date;
    }
    public string GetTitle()
    {
        return _eventTitle;
    }
}