namespace LibraryManagementSystem;

public class Library
{
    private readonly List<Book> books = new();
    private readonly List<Member> members = new();
    private int nextMemberId = 1;
    private int nextCardNumber = 1001;

    public bool AddBook(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title) ||
            string.IsNullOrWhiteSpace(book.Author) ||
            string.IsNullOrWhiteSpace(book.ISBN) ||
            books.Any(b => b.ISBN.Equals(book.ISBN, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        books.Add(book);
        return true;
    }

    public bool RemoveBook(string isbn)
    {
        Book? book = FindBook(isbn);
        if (book == null || !book.IsAvailable)
            return false;

        books.Remove(book);
        return true;
    }

    public void DisplayAllBooks()
    {
        Console.WriteLine("\n--- All Books ---");
        if (books.Count == 0)
        {
            Console.WriteLine("No books found.");
            return;
        }

        foreach (Book book in books)
            Console.WriteLine(book);
    }

    public void DisplayAvailableBooks()
    {
        Console.WriteLine("\n--- Available Books ---");
        List<Book> availableBooks = books.Where(b => b.IsAvailable).ToList();

        if (availableBooks.Count == 0)
        {
            Console.WriteLine("No available books.");
            return;
        }

        foreach (Book book in availableBooks)
            Console.WriteLine(book);
    }

    public Member? RegisterMember(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        LibraryCard card = new LibraryCard($"LIB-{nextCardNumber++}");
        Member member = new Member(nextMemberId++, name.Trim(), card);
        members.Add(member);
        return member;
    }

    public void DisplayMembers()
    {
        Console.WriteLine("\n--- Library Members ---");
        if (members.Count == 0)
        {
            Console.WriteLine("No members registered.");
            return;
        }

        foreach (Member member in members)
            Console.WriteLine(member);
    }

    public bool BorrowBook(string cardNumber, string isbn, int loanDays)
    {
        Member? member = FindMemberByCard(cardNumber);
        Book? book = FindBook(isbn);

        if (member == null || book == null || !book.IsAvailable || loanDays <= 0)
            return false;

        book.MarkAsBorrowed();
        member.BorrowedBooks.Add(new BorrowRecord(book, loanDays));
        return true;
    }

    public bool ReturnBook(string cardNumber, string isbn)
    {
        Member? member = FindMemberByCard(cardNumber);
        if (member == null)
            return false;

        BorrowRecord? record = member.BorrowedBooks
            .FirstOrDefault(r => r.Book.ISBN.Equals(isbn, StringComparison.OrdinalIgnoreCase)
                                 && !r.IsReturned);

        if (record == null)
            return false;

        record.MarkAsReturned();
        record.Book.MarkAsReturned();
        return true;
    }

    public void DisplayBorrowedBooks(string cardNumber)
    {
        Member? member = FindMemberByCard(cardNumber);
        if (member == null)
        {
            Console.WriteLine("Member/card not found.");
            return;
        }

        Console.WriteLine($"\n--- Borrowing History for {member.Name} ---");
        if (member.BorrowedBooks.Count == 0)
        {
            Console.WriteLine("This member has no borrowing records.");
            return;
        }

        foreach (BorrowRecord record in member.BorrowedBooks)
            Console.WriteLine(record);
    }

    private Book? FindBook(string isbn)
    {
        return books.FirstOrDefault(b =>
            b.ISBN.Equals(isbn.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    private Member? FindMemberByCard(string cardNumber)
    {
        return members.FirstOrDefault(m =>
            m.Card.CardNumber.Equals(cardNumber.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
