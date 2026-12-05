using System;
public class Video
{
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _listOfComments;
    public Video(string Title, string Author, int Length, List<Comment> ListOfComments)
    {
        _title = Title;
        _author = Author;
        _length = Length;
        _listOfComments = ListOfComments;
    }
    public void Display()
    {
        Console.WriteLine($"Title: {_title}");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("-VVV-Statistics-VVV-");
        Console.WriteLine($"Author: {_author}");
        Console.WriteLine($"Length (in seconds): {_length}");
        Console.WriteLine($"Number of comments: {_listOfComments.Count}");
        Console.WriteLine("----------------------------------------");
        foreach (Comment NewComment in _listOfComments)
        {
            NewComment.Display();
        }
    }
}