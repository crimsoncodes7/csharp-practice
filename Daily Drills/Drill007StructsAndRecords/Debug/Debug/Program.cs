namespace Debug;

class Program
{
    struct Book
    {
        public string Title;
        public string Author;
        public int Pages;
    
        public Book(string title, string author, int pages)
        {
            Title = title;
            Author = author;
            Pages = pages; // Pages was not assigned an initialised in the constructor
        }
    }
    
    static void Main(string[] args)
    {
        Book book = new Book("The Hobbit", "J.R.R. Tolkien", 310);

        Console.WriteLine($"Title: {book.Title}"); // variable name was incorrect, so inaccessible. 
        Console.WriteLine($"Author: {book.Author}");
        Console.WriteLine($"Pages: {book.Pages}");
    }
}