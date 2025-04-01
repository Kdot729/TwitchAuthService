using MongoDB.Driver;
using TwitchAuthService.Models;

namespace TwitchAuthService.Services
{
    public class TwitchTokenService
    {
        private readonly IMongoCollection<TwitchToken> _collection;

        public TwitchTokenService(IConfiguration config)
        {
            var mongoClient = new MongoClient(config["MongoDB:ConnectionString"]);
            var database = mongoClient.GetDatabase(config["MongoDB:DatabaseName"]);
            _collection = database.GetCollection<TwitchToken>(config["MongoDB:CollectionName"]);
        }

        public async Task<TwitchToken> GetLatestTokenAsync()
        {
            return await _collection.Find(document => true).SortByDescending(token => token.CreatedAt).FirstOrDefaultAsync();
        }

        public async Task StoreTokenAsync(TwitchToken token)
        {
            await _collection.InsertOneAsync(token);
        }

        public async Task DeleteOldTokensAsync()
        {
            await _collection.DeleteManyAsync(document => true);
        }
    }
}
