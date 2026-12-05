namespace LibraryManagementSystem;

public class LibraryCard
{
    public string CardNumber { get; private set; }

    public LibraryCard(string cardNumber)
    {
        CardNumber = cardNumber;
    }
}
