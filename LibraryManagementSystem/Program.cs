
Library library = new Library();

bool running = true;

while (running)
{
    Console.WriteLine("\n===== LIBRARY MANAGEMENT SYSTEM =====");
    Console.WriteLine("1. Add Book");
    Console.WriteLine("2. Display All Books");
    Console.WriteLine("3. Search Book");
    Console.WriteLine("4. Register Member");
    Console.WriteLine("5. Issue Book");
    Console.WriteLine("6. Return Book");
    Console.WriteLine("7. Remove Book");
    Console.WriteLine("8. Exit");

    Console.Write("Enter your choice: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Please enter a valid number.");
        continue;
    }

    switch (choice)
    {
        case 1:
            Console.Write("Enter Book ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid Book ID.");
                break;
            }

            Console.Write("Enter Title: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Enter Author: ");
            string author = Console.ReadLine() ?? "";

            Console.Write("Enter Publication Year: ");
            if (!int.TryParse(Console.ReadLine(), out int year))
            {
                Console.WriteLine("Invalid year.");
                break;
            }

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(author))
            {
                Console.WriteLine("Title and author cannot be empty.");
                break;
            }

            library.AddBook(new Book(id, title, author, year));
            break;

        case 2:
            library.DisplayBook();
            break;

        case 3:
            Console.Write("Enter Book ID to search: ");

            if (!int.TryParse(Console.ReadLine(), out int searchId))
            {
                Console.WriteLine("Invalid Book ID.");
                break;
            }

            Book? foundBook = library.SearchBook(searchId);

            if (foundBook == null)
                Console.WriteLine("Book not found.");
            else
                foundBook.DisplayDetails();

            break;

        case 4:
            Console.Write("Enter Member ID: ");

            if (!int.TryParse(Console.ReadLine(), out int memberId))
            {
                Console.WriteLine("Invalid Member ID.");
                break;
            }

            Console.Write("Enter Member Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Contact: ");
            string contact = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(contact))
            {
                Console.WriteLine("Name and contact cannot be empty.");
                break;
            }

            library.RegisterMember(new Member(memberId, name, contact));
            break;

        case 5:
            Console.Write("Enter Book ID: ");
            if (!int.TryParse(Console.ReadLine(), out int issueBookId))
            {
                Console.WriteLine("Invalid Book ID.");
                break;
            }

            Console.Write("Enter Member ID: ");
            if (!int.TryParse(Console.ReadLine(), out int issueMemberId))
            {
                Console.WriteLine("Invalid Member ID.");
                break;
            }

            library.IsIssuedBook(issueBookId, issueMemberId);
            break;

        case 6:
            Console.Write("Enter Book ID: ");
            if (!int.TryParse(Console.ReadLine(), out int returnBookId))
            {
                Console.WriteLine("Invalid Book ID.");
                break;
            }

            Console.Write("Enter Member ID: ");
            if (!int.TryParse(Console.ReadLine(), out int returnMemberId))
            {
                Console.WriteLine("Invalid Member ID.");
                break;
            }

            library.ReturnBook(returnBookId, returnMemberId);
            break;

        case 7:
            Console.Write("Enter Book ID to remove: ");

            if (!int.TryParse(Console.ReadLine(), out int removeId))
            {
                Console.WriteLine("Invalid Book ID.");
                break;
            }

            library.RemoveBook(removeId);
            break;

        case 8:
            running = false;
            Console.WriteLine("Thank you for using the library system!");
            break;

        default:
            Console.WriteLine("Invalid choice. Select 1 to 8.");
            break;
    }
}
