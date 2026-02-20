using BookManager.Api.Dtos;
using BookManager.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookManager.Api.Controllers;

[ApiController]
[Route("api/books")]
public sealed class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    /// <summary>
    /// Returns all books ordered by id ascending.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<BookResponse>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        return Ok(_bookService.GetAll());
    }

    /// <summary>
    /// Returns a single book by id.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(BookResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var book = _bookService.GetById(id);
        return book is null ? NotFound() : Ok(book);
    }

    /// <summary>
    /// Creates a new book.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(BookResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Create([FromBody] CreateBookRequest request)
    {
        var (book, error) = _bookService.Create(request);

        if (error is not null)
        {
            return ProblemFromServiceError(error);
        }

        return CreatedAtAction(nameof(GetById), new { id = book!.Id }, book);
    }

    /// <summary>
    /// Updates an existing book by id.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(BookResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Update(int id, [FromBody] UpdateBookRequest request)
    {
        var (book, error) = _bookService.Update(id, request);

        if (error is not null)
        {
            return ProblemFromServiceError(error);
        }

        return Ok(book);
    }

    /// <summary>
    /// Deletes a book by id.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var wasDeleted = _bookService.Delete(id);
        return wasDeleted ? NoContent() : NotFound();
    }

    private IActionResult ProblemFromServiceError(BookOperationError error)
    {
        return error.Type switch
        {
            BookOperationErrorType.Validation => BadRequest(new ValidationProblemDetails(CreateValidationDictionary(error))
            {
                Title = "Validation failed",
                Status = StatusCodes.Status400BadRequest
            }),
            BookOperationErrorType.Conflict => Conflict(new ProblemDetails
            {
                Title = "Conflict",
                Status = StatusCodes.Status409Conflict,
                Detail = error.Message
            }),
            BookOperationErrorType.NotFound => NotFound(new ProblemDetails
            {
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = error.Message
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    private static Dictionary<string, string[]> CreateValidationDictionary(BookOperationError error)
    {
        var key = string.IsNullOrWhiteSpace(error.Field) ? "request" : error.Field;
        return new Dictionary<string, string[]>
        {
            [key] = new[] { error.Message }
        };
    }
}
