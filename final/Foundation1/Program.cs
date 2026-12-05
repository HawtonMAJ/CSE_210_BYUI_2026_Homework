using System;

class Program
{
    static void Main(string[] args)
    {
        Comment Comment1 = new Comment("Bingus", "This video isn't directly talking about my issues so I am going to report you!");
        Comment Comment2 = new Comment("Wolfman12345", "Big likes");
        Comment Comment3 = new Comment("SunnySkies", "I learned something new today. Thanks for sharing!");
        Comment Comment4 = new Comment("TechTraveler42", "The explanation was clear and easy to follow.");
        Comment Comment5 = new Comment("CoffeeAndCode", "That chorus has been stuck in my head all day.");
        Comment Comment6 = new Comment("PixelPirate", "The music video is amazing, and the visuals match the song perfectly.");
        Comment Comment7 = new Comment("NatureNerd", "I listened to this twice and noticed a new detail in the music both times.");
        List<Comment> Video1Comments = new List<Comment>();
        Video1Comments.Add(Comment1);
        Video1Comments.Add(Comment2);
        Video1Comments.Add(Comment3);
        Video1Comments.Add(Comment4);
        List<Comment> Video2Comments = new List<Comment>();
        Video2Comments.Add(Comment5);
        Video2Comments.Add(Comment6);
        Video2Comments.Add(Comment7);
        Video Video1 = new Video("How to spell the word the","Spellig_Man",1200,Video1Comments);
        Video Video2 = new Video("Wrapping the Alphabet","Profesh_Songer",35,Video2Comments);
        Console.Clear();
        Video1.Display();
        Video2.Display();
    }
}