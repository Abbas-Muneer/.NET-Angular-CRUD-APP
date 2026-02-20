using BookManager.Api.Domain;
using BookManager.Api.Dtos;
using BookManager.Api.Repositories;

namespace BookManager.Api.Services;

public sealed class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly ILogger<BookService> _logger;

    public BookService(IBookRepository bookRepository, ILogger<BookService> logger)
    {
        _bookRepository = bookRepository;
        _logger = logger;
    }

    public IReadOnlyCollection<BookResponse> GetAll()
    {
        return _bookRepository.GetAll()
            .Select(MapToResponse)
            .ToArray();
    }

    public BookResponse? GetById(int id)
    {
        var book = _bookRepository.GetById(id);
        return book is null ? null : MapToResponse(book);
    }

    public (BookResponse? Book, BookOperationError? Error) Create(CreateBookRequest request)
    {
        var validationError = ValidateIsbn(request.Isbn);

        if (validationError is not null)
        {
            return (null, validationError);
        }

        if (!request.PublicationDate.HasValue)
        {
            return (null, new BookOperationError(BookOperationErrorType.Validation, "publicationDate", "Publication date is required."));
        }

        var normalizedIsbn = IsbnValidator.Normalize(request.Isbn);

        if (_bookRepository.IsIsbnInUse(normalizedIsbn))
        {
            return (null, new BookOperationError(BookOperationErrorType.Conflict, "isbn", "A book with this ISBN already exists."));
        }

        var book = new Book
        {
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            Isbn = request.Isbn.Trim(),
            PublicationDate = request.PublicationDate.Value
        };

        var createdBook = _bookRepository.Add(book);
        _logger.LogInformation("Created book {BookId}", createdBook.Id);

        return (MapToResponse(createdBook), null);
    }

    public (BookResponse? Book, BookOperationError? Error) Update(int id, UpdateBookRequest request)
    {
        var existing = _bookRepository.GetById(id);

        if (existing is null)
        {
            return (null, new BookOperationError(BookOperationErrorType.NotFound, string.Empty, $"Book with id {id} was not found."));
        }

        var validationError = ValidateIsbn(request.Isbn);

        if (validationError is not null)
        {
            return (null, validationError);
        }

        if (!request.PublicationDate.HasValue)
        {
            return (null, new BookOperationError(BookOperationErrorType.Validation, "publicationDate", "Publication date is required."));
        }

        var normalizedIsbn = IsbnValidator.Normalize(request.Isbn);

        if (_bookRepository.IsIsbnInUse(normalizedIsbn, id))
        {
            return (null, new BookOperationError(BookOperationErrorType.Conflict, "isbn", "A book with this ISBN already exists."));
        }

        existing.Title = request.Title.Trim();
        existing.Author = request.Author.Trim();
        existing.Isbn = request.Isbn.Trim();
        existing.PublicationDate = request.PublicationDate.Value;

        var wasUpdated = _bookRepository.Update(existing);

        if (!wasUpdated)
        {
            return (null, new BookOperationError(BookOperationErrorType.NotFound, string.Empty, $"Book with id {id} was not found."));
        }

        _logger.LogInformation("Updated book {BookId}", id);
        return (MapToResponse(existing), null);
    }

    public bool Delete(int id)
    {
        var wasDeleted = _bookRepository.Delete(id);

        if (wasDeleted)
        {
            _logger.LogInformation("Deleted book {BookId}", id);
        }

        return wasDeleted;
    }

    private static BookResponse MapToResponse(Book book)
    {
        return new BookResponse
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Isbn = book.Isbn,
            PublicationDate = book.PublicationDate
        };
    }

    private static BookOperationError? ValidateIsbn(string isbn)
    {
        if (!IsbnValidator.IsValid(isbn))
        {
            return new BookOperationError(
                BookOperationErrorType.Validation,
                "isbn",
                "ISBN must be 10 to 13 digits after removing hyphens.");
        }

        return null;
    }
}
