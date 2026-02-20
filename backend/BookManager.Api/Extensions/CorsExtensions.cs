namespace BookManager.Api.Extensions;

public static class CorsExtensions
{
    public const string PolicyName = "FrontendCors";

    public static IServiceCollection AddBookManagerCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
            {
                policy.WithOrigins("http://localhost:4200")
                    .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                    .WithHeaders("Content-Type", "Authorization");
            });
        });

        return services;
    }
}
