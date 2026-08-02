namespace SmallProblem;

class Program
{
    static void Main(string[] args)
    {
        List<Book> books = new List<Book>
        {
            new Book("The Hobbit", "J.R.R. Tolkien"),
            new Book("1984", "George Orwell"),
            new Book("Dune", "Frank Herbert")
        };
        
        PrintBooks(books);
        Console.WriteLine();
        
        ProcessLoan(books, "borrow", "borrowed by you.", "borrowed.");
        Console.WriteLine();
        ProcessLoan(books, "borrow", "borrowed by you.", "borrowed.");
        Console.WriteLine();
        ProcessLoan(books, "return", "in the library.", "returned.");
        Console.WriteLine();
        ProcessLoan(books, "return", "in the library.", "returned.");
        Console.WriteLine();
        
        PrintBooks(books);
    }

    static void PrintBooks(List<Book> books)
    {
        foreach (var book in books)
        {
            Console.WriteLine($"{book.Title} - {(book.IsBorrowed ? "Unavailable" : "Available")}");
        }
    }

    static int FindBookIndex(List<Book> books, string title)
    {
        for (int i = 0; i < books.Count; i++)
        {
            if (books[i].Title.ToLower() == title.ToLower())
            {
                return i;
            }
        }
        return -1;
    }

    static void ProcessLoan(List<Book> books, string loanType, string loanStatus, string loanAction)
    {
        Console.Write($"Book to {loanType}: ");
        int index = FindBookIndex(books, Console.ReadLine());
        if (index == -1)
        {
            Console.WriteLine("Book not found.");
            return;
        }
        
        bool success = loanType switch
        {
            "borrow" => books[index].Borrow(),
            "return" => books[index].Return(),
        };
        Console.WriteLine(success ? $"Book {loanAction}" : $"Book is already {loanStatus}");
    }

    class Book
    {
        public readonly string Title;
        public readonly string Author;
        private bool isBorrowed = false;
        public bool IsBorrowed => isBorrowed;

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }

        public bool Borrow()
        {
            if (isBorrowed) return false;
            isBorrowed = true;
            return true;
        }

        public bool Return()
        {
            if (!isBorrowed) return false;
            isBorrowed = false;
            return true;
        }
    }
}