using BookManager.Api.Repositories;
using BookManager.Api.Services;

namespace BookManager.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBookManagerServices(this IServiceCollection services)
    {
        services.AddSingleton<IBookRepository, InMemoryBookRepository>();
        services.AddScoped<IBookService, BookService>();
        return services;
    }
}
