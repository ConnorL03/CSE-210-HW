using System;

class Program
{
    static void Main(string[] args)
    {
        Running running = new Running();
        running.SetDistance(3);
        running.SetDate("03 Nov 2026");
        running.SetDuration(30);
        Console.WriteLine(running.GetSummary());

        
        Cycling cycling = new Cycling();
        cycling.SetSpeed(6);
        cycling.SetDate("04 Nov 2026");
        cycling.SetDuration(30);
        Console.WriteLine(cycling.GetSummary());


        Swimming swimming = new Swimming();
        swimming.SetNumberOfLaps(20);
        swimming.SetDate("05 Nov 2026");
        swimming.SetDuration(30);
        Console.WriteLine(swimming.GetSummary());
    }
}
