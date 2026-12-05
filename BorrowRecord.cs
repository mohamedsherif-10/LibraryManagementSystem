namespace LibraryManagementSystem;

public class BorrowRecord
{
    public Book Book { get; private set; }
    public DateTime BorrowDate { get; private set; }
    public DateTime DueDate { get; private set; }
    public DateTime? ReturnDate { get; private set; }

    public BorrowRecord(Book book, int loanDays)
    {
        Book = book;
        BorrowDate = DateTime.Today;
        DueDate = BorrowDate.AddDays(loanDays);
        ReturnDate = null;
    }

    public bool IsReturned => ReturnDate.HasValue;

    public void MarkAsReturned()
    {
        ReturnDate = DateTime.Today;
    }

    public override string ToString()
    {
        string status = IsReturned ? $"Returned on {ReturnDate:yyyy-MM-dd}" : "Not returned";
        return $"{Book.Title} (ISBN: {Book.ISBN}) | Borrowed: {BorrowDate:yyyy-MM-dd} | Due: {DueDate:yyyy-MM-dd} | {status}";
    }
}
