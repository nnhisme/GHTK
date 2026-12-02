using MongoDB.Driver;

namespace Ghtk.Api.Bootstraping;

public static class MongoDbClientExtension
{
    public static IServiceCollection AddMongoDbClient(this IServiceCollection services)
    {
        var mongoDbConnectionString = Environment.GetEnvironmentVariable("MONGODB_CONNECTION_STRING") ?? throw new InvalidOperationException("MONGODB_CONNECTION_STRING is not configured.");
        var mongoDbDatabaseName = Environment.GetEnvironmentVariable("MONGODB_DATABASE_NAME") ?? throw new InvalidOperationException("MONGODB_DATABASE_NAME is not configured.");

        services.AddSingleton<IMongoClient>(sp =>
        {
            return new MongoClient(mongoDbConnectionString);
        });

        services.AddSingleton(sp =>
        {
            var client = sp.GetRequiredService<IMongoClient>();
            return client.GetDatabase(mongoDbDatabaseName);
        });

        return services;
    }
}