using System;
using System.Collections.Generic;
using System.Transactions;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();
        
        // Video # 1

        Video _video1 = new Video("This Video should go viral", "I am a Youtuber", 300);

        Comment _comment1 = new Comment();
        _comment1._name = "RandomCommenter";
        _comment1._comment = "Niice Duude!";
        _video1.AddComment(_comment1);

        Comment _comment2 = new Comment();
        _comment2._name = "Shaq";
        _comment2._comment = "Great video!";
        _video1.AddComment(_comment2);

        Comment _comment3 = new Comment();
        _comment3._name = "Jim Bean";
        _comment3._comment = "I enjoyed watching this.";
        _video1.AddComment(_comment3);

        videos.Add(_video1);

        // Video # 2 

        Video _video2 = new Video("My Second Viral Video", "I am a Youtuber", 420);

        Comment _comment4 = new Comment();
        _comment4._name = "Alex";
        _comment4._comment = "This was really helpful!";
        _video2.AddComment(_comment4);

        Comment _comment5 = new Comment();
        _comment5._name = "Taylor";
        _comment5._comment = "I learned something new.";
        _video2.AddComment(_comment5);

        Comment _comment6 = new Comment();
        _comment6._name = "Jordan";
        _comment6._comment = "Great editing and explanation!";
        _video2.AddComment(_comment6);

        videos.Add(_video2);
        
        // Video # 3

        Video _video3 = new Video("My Third Viral Video", "I am a Youtuber", 540);

        Comment _comment7 = new Comment();
        _comment7._name = "Morgan";
        _comment7._comment = "This video was awesome!";
        _video3.AddComment(_comment7);

        Comment _comment8 = new Comment();
        _comment8._name = "Casey";
        _comment8._comment = "I really appreciate the clear explanation.";
        _video3.AddComment(_comment8);

        Comment _comment9 = new Comment();
        _comment9._name = "Riley";
        _comment9._comment = "Can't wait for the next video!";
        _video3.AddComment(_comment9);

        videos.Add(_video3);

        Console.WriteLine("VideoComments Program!");
        Console.WriteLine();

        foreach (Video video in videos)
        {
            video.DisplayVideo();
            video.DisplayComments();
            Console.WriteLine("---");
        }
    }
}