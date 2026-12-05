# Library Management System (C#)

A beginner-friendly Console Application demonstrating Object-Oriented Programming concepts.

## Features
- Add, remove, and display books.
- Display available books only.
- Register library members and generate unique library card numbers.
- Borrow available books using a library card.
- Return books and validate that the member borrowed them.
- Store borrowing dates, due dates, and return dates.
- Prevent duplicate ISBNs and borrowing unavailable books.

## Requirements
- .NET 8 SDK
- Visual Studio, Visual Studio Code, or another C# editor

## Run
Open a terminal in the project folder and run:

```bash
dotnet run
```

## Main classes
- `Book`: book information and availability.
- `Member`: member information and borrowing records.
- `LibraryCard`: unique card number for each member.
- `BorrowRecord`: borrow date, due date, and return date.
- `Library`: manages books, members, borrowing, and returning.

## OOP concepts
- **Encapsulation:** properties use private setters, and the library keeps its lists private.
- **Abstraction:** the `Library` class exposes simple operations while hiding its internal search and validation logic.
- **Objects and Classes:** the program creates Book, Member, LibraryCard, and BorrowRecord objects.

This project uses a Console interface and stores data in memory while the program is running. Data is reset when the application closes.
