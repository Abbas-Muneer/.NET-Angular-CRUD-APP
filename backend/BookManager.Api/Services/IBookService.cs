using BookManager.Api.Dtos;

namespace BookManager.Api.Services;

public interface IBookService
{
    IReadOnlyCollection<BookResponse> GetAll();

    BookResponse? GetById(int id);

    (BookResponse? Book, BookOperationError? Error) Create(CreateBookRequest request);

    (BookResponse? Book, BookOperationError? Error) Update(int id, UpdateBookRequest request);

    bool Delete(int id);
}
