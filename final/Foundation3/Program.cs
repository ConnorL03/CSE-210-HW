using System;

class Program
{
    static void Main(string[] args)
    {
        Address lectureAddress = new Address();
        lectureAddress.SetAddress("123 Main Street Springfield, Illinois USA");

        string title = "The Future of Technology";
        string description = "A talk about emerging technology and its impact.";
        string date = "2025-06-15";
        string time = "18:00";
        string speaker = "Alex Johnson";
        int capacity = 100;
        Lecture lecture = new Lecture(title, description, date, time, lectureAddress, speaker, capacity);

        lecture.StandardDetails();
        Console.WriteLine();

        lecture.FullDetails();
        Console.WriteLine();

        lecture.ShortDescription();
        Console.WriteLine();

        Address receptionAddress = new Address();
        receptionAddress.SetAddress("456 BYU Cougars lane Provo, Utah USA");


        string receptionTitle = "Jim's Wedding Reception";
        string receptionDescription = "A wedding reception for the bride and grooms families.";
        string receptionDate = "2025-07-20";
        string receptionTime = "19:00";
        string email = "RSVP at rsvp@example.com";
        Reception reception = new Reception(receptionTitle, receptionDescription, receptionDate, receptionTime, receptionAddress, email);

        reception.StandardDetails();
        Console.WriteLine();

        reception.FullDetails();
        Console.WriteLine();

        reception.ShortDescription();
        Console.WriteLine();

        Address outdoorAddress = new Address();
        outdoorAddress.SetAddress("768 Greenhurst, Nampa Idaho, USA");

        string outdoorTitle = "Summer Community Picnic";
        string outdoorDescription = "A family-friendly picnic with games and food in the park.";
        string outdoorDate = "2025-08-10";
        string outdoorTime = "12:30";
        string weather = "Sunny, with a high of 82 degrees Fahrenheit";
        
        OutdoorGathering outdoorGathering = new OutdoorGathering(outdoorTitle, outdoorDescription, outdoorDate, outdoorTime, outdoorAddress, weather);

        outdoorGathering.StandardDetails();
        Console.WriteLine();

        outdoorGathering.FullDetails();
        Console.WriteLine();

        outdoorGathering.ShortDescription();
        Console.WriteLine();
    }
}