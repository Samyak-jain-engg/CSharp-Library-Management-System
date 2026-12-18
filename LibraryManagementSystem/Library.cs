class Library : ILibraryOperations
{
    private List<Book>books = new List<Book>();
    private List<Member>members = new List<Member>();

    public void AddBook(Book book)
    {
        books.Add(book);
        Console.WriteLine("Book Added Successfully");
    }

    public  void DisplayBook()
    {
        foreach (Book book in books)
        {
            book.DisplayDetails();
            Console.WriteLine("-----------------------------------");
        }
    }
    
    public Book? SearchBook(int id)
    {
        foreach(Book book in books)
        {
            if(book.Id == id)
            {
                return book;

            }
        }

        return null;
    }

    public void RegisterMember(Member member)
    {
        members.Add(member);
        Console.WriteLine("Member register successfully");

    }

    public void IsIssuedBook(int bookId,int memberId)
    {
        Book book  = SearchBook(bookId);

        if(book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        if(book.IsIssued)
        {
            Console.WriteLine("Book is already issued.");
            return;
        }

        bool memberExists = false;

        foreach (Member member in members)
        {
            if (member.Id == memberId)
            {
                memberExists = true;
                break;
            }
        }

        if(!memberExists)
        {
            Console.WriteLine("Member not found.");
            return;
        }
        book.MarkAsIssued();
        Console.WriteLine("Book issued successfully.");
    }

    public void ReturnBook(int bookId, int memberId)
    {
        Book book = SearchBook(bookId);

        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        if (!book.IsIssued)
        {
            Console.WriteLine("Book is not issued.");
            return;
        }

        book.MarkAsReturned();
        Console.WriteLine("Book returned successfully.");

    }

    public void RemoveBook(int bookId)
    {
        Book book = SearchBook(bookId);

        if(book == null)
        {
            Console.WriteLine("Book not found");
            return;
        }

        if(book.IsIssued)
        {
            Console.WriteLine("Cannot remove an issued book");
            return;
        }

        books.Remove(book);
        Console.WriteLine("book removed successfully removed ");
    }
}