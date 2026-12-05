using LibraryManagementSystem;

Library library = new Library();
bool running = true;

while (running)
{
    Console.WriteLine("\n===== LIBRARY MANAGEMENT SYSTEM =====");
    Console.WriteLine("1. Add book");
    Console.WriteLine("2. Remove book");
    Console.WriteLine("3. Display all books");
    Console.WriteLine("4. Display available books");
    Console.WriteLine("5. Register member");
    Console.WriteLine("6. Display members");
    Console.WriteLine("7. Borrow book");
    Console.WriteLine("8. Return book");
    Console.WriteLine("9. Display member borrowed books");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Book title: ");
            string title = Console.ReadLine() ?? "";
            Console.Write("Author: ");
            string author = Console.ReadLine() ?? "";
            Console.Write("ISBN: ");
            string isbn = Console.ReadLine() ?? "";
            Console.WriteLine(library.AddBook(new Book(title, author, isbn))
                ? "Book added successfully."
                : "A book with this ISBN already exists, or the input is invalid.");
            break;

        case "2":
            Console.Write("Enter ISBN: ");
            Console.WriteLine(library.RemoveBook(Console.ReadLine() ?? "")
                ? "Book removed successfully."
                : "Book not found or currently borrowed.");
            break;

        case "3":
            library.DisplayAllBooks();
            break;

        case "4":
            library.DisplayAvailableBooks();
            break;

        case "5":
            Console.Write("Member name: ");
            string name = Console.ReadLine() ?? "";
            Member? member = library.RegisterMember(name);
            if (member != null)
            {
                Console.WriteLine($"Member registered. Member ID: {member.MemberId}");
                Console.WriteLine($"Library Card Number: {member.Card.CardNumber}");
            }
            else
            {
                Console.WriteLine("Please enter a valid name.");
            }
            break;

        case "6":
            library.DisplayMembers();
            break;

        case "7":
            Console.Write("Library card number: ");
            string borrowCard = Console.ReadLine() ?? "";
            Console.Write("Book ISBN: ");
            string borrowIsbn = Console.ReadLine() ?? "";
            Console.Write("Loan period in days (default 14): ");
            string daysInput = Console.ReadLine() ?? "";
            int days = int.TryParse(daysInput, out int parsedDays) && parsedDays > 0
                ? parsedDays : 14;

            Console.WriteLine(library.BorrowBook(borrowCard, borrowIsbn, days)
                ? "Book borrowed successfully."
                : "Borrowing failed. Check the card number and book availability.");
            break;

        case "8":
            Console.Write("Library card number: ");
            string returnCard = Console.ReadLine() ?? "";
            Console.Write("Book ISBN: ");
            string returnIsbn = Console.ReadLine() ?? "";
            Console.WriteLine(library.ReturnBook(returnCard, returnIsbn)
                ? "Book returned successfully."
                : "Returning failed. This member may not have borrowed this book.");
            break;

        case "9":
            Console.Write("Library card number: ");
            library.DisplayBorrowedBooks(Console.ReadLine() ?? "");
            break;

        case "0":
            running = false;
            Console.WriteLine("Goodbye!");
            break;

        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}
