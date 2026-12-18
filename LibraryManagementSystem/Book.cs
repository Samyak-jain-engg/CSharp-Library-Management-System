class Book
{
    public int Id{ get; set; }
    public string Title {get; set;}
    public string Author{get; set;}
    public int PublicationYear{get;set;}
    public bool IsIssued{get; private set;}

    public Book(int id, string title,string author,int publicationYear)
    {
        Id = id;
        Title = title;
        Author = author;
        PublicationYear = publicationYear;
        IsIssued = false;
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"Book ID :-{Id}");
        Console.WriteLine($"Title :-{Title}");
        Console.WriteLine($"Author :-{Author}");
        Console.WriteLine($"PublicationYear :-{PublicationYear}");
        Console.WriteLine($"status: {(IsIssued ? "Isissued" : "Available")}");

    }
    public void MarkAsIssued()
    {
        IsIssued = true;
    }

    public void MarkAsReturned()
    {
        IsIssued = false;
    }

}