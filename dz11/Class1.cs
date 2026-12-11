using System;

delegate int BookComparison(Book first, Book second);

class Book
{
    public string Title { get; }
    public string Author { get; }
    public string Publisher { get; }

    public Book(string title, string author, string publisher)
    {
        Title = title;
        Author = author;
        Publisher = publisher;
    }

    public override string ToString()
    {
        return $"«{Title}» — {Author}, издательство: {Publisher}";
    }
}

class BookCollection
{
    private Book[] books;

    public BookCollection(Book[] books)
    {
        this.books = (Book[])books.Clone();
    }

    public void Sort(BookComparison comparison)
    {
        Array.Sort(books, (first, second) => comparison(first, second));
    }

    public void Print()
    {
        foreach (Book book in books)
            Console.WriteLine(book);
    }
}

class Program
{
    static int CompareByTitle(Book first, Book second)
    {
        return StringComparer.CurrentCultureIgnoreCase.Compare(
            first.Title, second.Title);
    }

    static int CompareByAuthor(Book first, Book second)
    {
        return StringComparer.CurrentCultureIgnoreCase.Compare(
            first.Author, second.Author);
    }

    static int CompareByPublisher(Book first, Book second)
    {
        return StringComparer.CurrentCultureIgnoreCase.Compare(
            first.Publisher, second.Publisher);
    }

    static void Main()
    {
        Book[] books =
        {
            new Book("Война и мир", "Лев Толстой", "Азбука"),
            new Book("Преступление и наказание", "Фёдор Достоевский", "Эксмо"),
            new Book("Мастер и Маргарита", "Михаил Булгаков", "АСТ")
        };

        BookCollection collection = new BookCollection(books);

        Console.WriteLine("Сортировка по названию:");
        collection.Sort(CompareByTitle);
        collection.Print();

        Console.WriteLine("\nСортировка по автору:");
        collection.Sort(CompareByAuthor);
        collection.Print();

        Console.WriteLine("\nСортировка по издательству:");
        collection.Sort(CompareByPublisher);
        collection.Print();
    }
}