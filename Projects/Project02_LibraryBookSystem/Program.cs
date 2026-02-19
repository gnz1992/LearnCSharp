// See https://aka.ms/new-console-template for more information


var library = new Library(){Name = "City Library Catalog"};

var book1 = new Book
{
    Title        = "The Great Gatsby",
    Author       = "F. Scott Fitzgerald",
    Genre        = BookGenre.Fiction,
    Status       = BookStatus.Available,
    BorrowerName = null
};

var book2 = new Book
{
    Title        = "A Brief History of Time",
    Author       = "Stephen Hawking",
    Genre        = BookGenre.Science,
    Status       = BookStatus.Available,
    BorrowerName = "John Smith"
};

var book3 = new Book
{
    Title        = "The Hobbit",
    Author       = "J.R.R. Tolkien",
    Genre        = BookGenre.Fiction,
    Status       = BookStatus.Available,
    BorrowerName = null
};

var book4 = new Book
{
    Title        = "Gone Girl",
    Author       = "Gillian Flynn",
    Genre        = BookGenre.Other,
    Status       = BookStatus.Reserverd,
    BorrowerName = "Emily Davis"
};

var book5 = new Book
{
    Title        = "Steve Jobs",
    Author       = "Walter Isaacson",
    Genre        = BookGenre.NonFiction,
    Status       = BookStatus.Reserverd,
    BorrowerName = "Michael Chen"
};

var book6 = new Book
{
    Title        = "The Name of the Rose",
    Author       = "Umberto Eco",
    Genre        = BookGenre.Science,
    Status       = BookStatus.Available,
    BorrowerName = null
};

var book7 = new Book
{
    Title        = "Pride and Prejudice",
    Author       = "Jane Austen",
    Genre        = BookGenre.History,
    Status       = BookStatus.Available,
    BorrowerName = null
};

var book8 = new Book
{
    Title        = "Sapiens",
    Author       = "Yuval Noah Harari",
    Genre        = BookGenre.NonFiction,
    Status       = BookStatus.Lost,
    BorrowerName = "Alex Turner"
};

var book9 = new Book
{
    Title        = "Dune",
    Author       = "Frank Herbert",
    Genre        = BookGenre.Fiction,
    Status       = BookStatus.Available,
    BorrowerName = null
};

var book10 = new Book
{
    Title        = "The Girl with the Dragon Tattoo",
    Author       = "Stieg Larsson",
    Genre        = BookGenre.Science,
    Status       = BookStatus.Available,
    BorrowerName = "Sarah Williams"
};

library.Books = new List<Book>
{
    book1, book2, book3, book4, book5,
    book6, book7, book8, book9, book10
};

System.Console.WriteLine("Welcome to " + library.Name);
System.Console.WriteLine("Menu:");

int choice = 0;
do
{
    System.Console.WriteLine("1. Show All Books");
    System.Console.WriteLine("2. Show All Availabe Books");
    System.Console.WriteLine("3. Show All Checked out Books");
    System.Console.WriteLine("4. Show All reserved Books");
    System.Console.WriteLine("5. Search by Author Books");
    System.Console.WriteLine("6. Search by Title Books");
    System.Console.WriteLine("7. Add Book");
    System.Console.WriteLine("8. Remove Book");
    System.Console.WriteLine("9. Exit");

    choice = int.Parse(Console.ReadLine());

    switch (choice)
    {
        case 1:
            library.PrintCatalog();
            break;
        case 2:
            library.GetAvailableBooks().ForEach(b => System.Console.WriteLine(b));
            break;
        case 3:
            library.GetCheckedOutBooks().ForEach(b => System.Console.WriteLine(b));
            break;
        case 4:
            library.GetReservedBooks().ForEach(b => System.Console.WriteLine(b));
            break;
        case 5:
            System.Console.WriteLine("author: ");
            var author = Console.ReadLine();
            System.Console.WriteLine(library.FindByAuthor(author));
            break;
        case 6:
            System.Console.WriteLine("title: ");
            var title = Console.ReadLine();
            System.Console.WriteLine(library.FindByTitle(title));
            break;
    }

} while (choice != 9);



public enum BookStatus
{
    Available,
    CheckedOut,
    Reserverd,
    Lost
}

public enum BookGenre
{
    Fiction,
    NonFiction,
    Science,
    History,
    Technology,
    Other
}

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public Guid ISBN { get; }
    public BookGenre Genre { get; set; }
    public BookStatus Status { get; set; }
    public string BorrowerName { get; set; }

    public Book()
    {
        ISBN = Guid.NewGuid();
        Status = BookStatus.Available;
    }

    public bool CheckOut(string borrowerName)
    {
        if (Status == BookStatus.Available)
        {
            Status = BookStatus.CheckedOut;
            BorrowerName = borrowerName;
            return true;
        }

        return false;
    }

    public bool Reserve(string borrowerName)
    {
        if (Status == BookStatus.Available)
        {
            Status = BookStatus.Reserverd;
            BorrowerName = borrowerName;
            return true;
        }

        return false;
    }

    public bool Return()
    {
        if (Status != BookStatus.CheckedOut)
        {
            return false;
        }
        Status = BookStatus.Available;
        return true;
    }

    public void MarkAsLost() => Status = BookStatus.Lost;
    public override string ToString() => $"{Title} - {Author} - {ISBN} - {Status}";

}

public class Library
{
    public string Name { get; set; }
    public List<Book> Books { get; set; } = new();

    public bool AddBook(Book book)
    {
        foreach (var b in Books)
        {
            if(b.ISBN == book.ISBN)
                return false;
        }
        Books.Add(book);
        return true;
    }

    public bool RemoveBook(string isbn)
    {
        
        foreach (var b in Books)
        {
            if(b.ISBN.ToString() == isbn && b.Status == BookStatus.Available)
            {
                Books.Remove(b);
                return true;  
            } 
                
        }
        
        return false;
    }

    public Book FindByISBN(string isbn) => Books.Find(b => b.ISBN.ToString().ToLower() == isbn.ToLower()) ?? null;
    public Book FindByTitle(string title) => Books.Find(b => b.Title.ToLower().Contains(title.ToLower())) ?? null;
    public Book FindByAuthor(string author) => Books.Find(b => b.Author.ToLower().Contains(author.ToLower())) ?? null;
    public Book FindByGenre(string genre) => Books.Find(b => b.Genre.ToString().Contains(genre.ToLower())) ?? null;

    public List<Book> GetCheckedOutBooks() => Books.Where(b => b.Status == BookStatus.CheckedOut).ToList();
    public List<Book> GetReservedBooks() => Books.Where(b => b.Status == BookStatus.Reserverd).ToList();
    public List<Book> GetAvailableBooks() => Books.Where(b => b.Status == BookStatus.Available).ToList();

    public void PrintCatalog()
    {
        var sortedBooks = Books.OrderBy(b => b.Status);

        foreach (var book in sortedBooks)
        {
            System.Console.WriteLine(book);
        }
    }


}