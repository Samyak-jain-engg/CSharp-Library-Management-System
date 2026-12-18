interface ILibraryOperations
{
    void AddBook(Book book);
    void DisplayBook();
    Book? SearchBook(int id);
    void IsIssuedBook(int bookId,int memberId);
    void ReturnBook(int bookId,int memberId);
    void RemoveBook(int bookId);
}