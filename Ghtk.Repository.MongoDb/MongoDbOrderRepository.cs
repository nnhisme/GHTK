using Ghtk.Repository.Abstractions;
using Ghtk.Repository.Abstractions.Entities;
using MongoDB.Driver;

namespace Ghtk.Repository.MongoDb;

public class MongoDbOrderRepository : IOrderRepository
{
    private readonly IMongoClient _mongoClient;

    private readonly IMongoDatabase _database;

    private readonly IMongoCollection<Order> _ordersCollection;
    public MongoDbOrderRepository(IMongoClient mongoClient)
    {
        _mongoClient = mongoClient;
        _database = _mongoClient.GetDatabase("Ghtk");
        _ordersCollection = _database.GetCollection<Order>("Orders");
    }
    public async Task<Order> CreateOrderAsync(Order order)
    {
        await _ordersCollection.InsertOneAsync(order);
        return order;
    }

    public async Task<Order> FindOrderAsync(string TrackingId, string partnerId)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.TrackingId, TrackingId) & Builders<Order>.Filter.Eq(o => o.PartnerId, partnerId);
        return await _ordersCollection.Find(filter).FirstOrDefaultAsync();
    }

    public async Task<bool> CancelOrderAsync(string TrackingId, string partnerId)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.TrackingId, TrackingId) & Builders<Order>.Filter.Eq(o => o.PartnerId, partnerId);
        var update = Builders<Order>.Update.Set(o => o.Status, -1); // Assuming -1 is the status code for "Cancelled"
        var result = await _ordersCollection.UpdateOneAsync(filter, update);
        return result.ModifiedCount > 0;
    }
}
