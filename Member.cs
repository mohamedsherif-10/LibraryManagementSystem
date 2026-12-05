namespace LibraryManagementSystem;

public class Member
{
    public int MemberId { get; private set; }
    public string Name { get; private set; }
    public LibraryCard Card { get; private set; }
    public List<BorrowRecord> BorrowedBooks { get; private set; }

    public Member(int memberId, string name, LibraryCard card)
    {
        MemberId = memberId;
        Name = name;
        Card = card;
        BorrowedBooks = new List<BorrowRecord>();
    }

    public override string ToString()
    {
        return $"Member ID: {MemberId} | Name: {Name} | Card: {Card.CardNumber}";
    }
}
