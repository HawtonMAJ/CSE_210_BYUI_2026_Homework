using System;
public class Comment
{
    private string _name;
    private string _content;
    public Comment(string Name, string Content)
    {
        _name = Name;
        _content = Content;
    }
    public void Display()
    {
        Console.WriteLine($"{_name}:{_content}");
    }
}