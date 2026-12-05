namespace LibraryManagementSystem;

public class Book
{
    public string Title { get; private set; }
    public string Author { get; private set; }
    public string ISBN { get; private set; }
    public bool IsAvailable { get; private set; }

    public Book(string title, string author, string isbn)
    {
        Title = title.Trim();
        Author = author.Trim();
        ISBN = isbn.Trim();
        IsAvailable = true;
    }

    public void MarkAsBorrowed()
    {
        IsAvailable = false;
    }

    public void MarkAsReturned()
    {
        IsAvailable = true;
    }

    public override string ToString()
    {
        string status = IsAvailable ? "Available" : "Borrowed";
        return $"Title: {Title} | Author: {Author} | ISBN: {ISBN} | Status: {status}";
    }
}
