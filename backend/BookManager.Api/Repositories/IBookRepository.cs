using BookManager.Api.Domain;

namespace BookManager.Api.Repositories;

public interface IBookRepository
{
    IReadOnlyCollection<Book> GetAll();

    Book? GetById(int id);

    Book Add(Book book);

    bool Update(Book book);

    bool Delete(int id);

    bool IsIsbnInUse(string normalizedIsbn, int? excludedBookId = null);
}
