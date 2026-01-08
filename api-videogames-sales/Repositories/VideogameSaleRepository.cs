using api_videogames_sales.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace api_videogames_sales.Repositories;

public class VideogameSaleRepository : IVideogameSaleRepository
{
    private readonly IMongoCollection<VideogameSale> _videogameSalesCollection;

    public VideogameSaleRepository(IOptions<DatabaseSettings> videogameSalesDatabaseSettings)
    {
        var mongoClient = new MongoClient(videogameSalesDatabaseSettings.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(videogameSalesDatabaseSettings.Value.DatabaseName);
        _videogameSalesCollection = mongoDatabase.GetCollection<VideogameSale>(videogameSalesDatabaseSettings.Value.CollectionName);
    }

    public async Task<List<VideogameSale>> GetAsync() =>
        await _videogameSalesCollection.Find(_ => true).ToListAsync();

    public async Task<VideogameSale?> GetAsync(string id) =>
        await _videogameSalesCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(VideogameSale newVideogameSale) =>
        await _videogameSalesCollection.InsertOneAsync(newVideogameSale);

    public async Task UpdateAsync(string id, VideogameSale updatedVideogameSale) =>
        await _videogameSalesCollection.ReplaceOneAsync(x => x.Id == id, updatedVideogameSale);

    public async Task RemoveAsync(string id) =>
        await _videogameSalesCollection.DeleteOneAsync(x => x.Id == id);
}