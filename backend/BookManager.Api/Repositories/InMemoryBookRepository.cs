using System.Collections.Concurrent;
using System.Threading;
using BookManager.Api.Domain;
using BookManager.Api.Services;

namespace BookManager.Api.Repositories;

public sealed class InMemoryBookRepository : IBookRepository
{
    private readonly ConcurrentDictionary<int, Book> _books = new();
    private int _idCounter;

    public InMemoryBookRepository()
    {
        Seed();
    }

    public IReadOnlyCollection<Book> GetAll()
    {
        return _books.Values
            .OrderBy(book => book.Id)
            .ToArray();
    }

    public Book? GetById(int id)
    {
        return _books.TryGetValue(id, out var book) ? Clone(book) : null;
    }

    public Book Add(Book book)
    {
        var id = Interlocked.Increment(ref _idCounter);
        var bookToPersist = Clone(book);
        bookToPersist.Id = id;
        _books.TryAdd(id, bookToPersist);
        return Clone(bookToPersist);
    }

    public bool Update(Book book)
    {
        if (!_books.TryGetValue(book.Id, out var existingBook))
        {
            return false;
        }

        var updatedBook = Clone(book);
        return _books.TryUpdate(book.Id, updatedBook, existingBook);
    }

    public bool Delete(int id)
    {
        return _books.TryRemove(id, out _);
    }

    public bool IsIsbnInUse(string normalizedIsbn, int? excludedBookId = null)
    {
        return _books.Values.Any(book =>
            (!excludedBookId.HasValue || book.Id != excludedBookId.Value)
            && IsbnValidator.Normalize(book.Isbn) == normalizedIsbn);
    }

    private void Seed()
    {
        var seedBooks = new[]
        {
            new Book
            {
                Title = "Clean Code",
                Author = "Robert C. Martin",
                Isbn = "978-0132350884",
                PublicationDate = new DateOnly(2008, 8, 1)
            },
            new Book
            {
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt",
                Isbn = "978-0135957059",
                PublicationDate = new DateOnly(2019, 9, 13)
            },
            new Book
            {
                Title = "Domain-Driven Design",
                Author = "Eric Evans",
                Isbn = "978-0321125217",
                PublicationDate = new DateOnly(2003, 8, 30)
            },
            new Book
            {
                Title = "Refactoring",
                Author = "Martin Fowler",
                Isbn = "978-0134757599",
                PublicationDate = new DateOnly(2018, 11, 20)
            },
            new Book
            {
                Title = "Designing Data-Intensive Applications",
                Author = "Martin Kleppmann",
                Isbn = "978-1449373320",
                PublicationDate = new DateOnly(2017, 3, 16)
            }
        };

        foreach (var book in seedBooks)
        {
            Add(book);
        }
    }

    private static Book Clone(Book book)
    {
        return new Book
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Isbn = book.Isbn,
            PublicationDate = book.PublicationDate
        };
    }
}
