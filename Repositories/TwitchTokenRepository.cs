using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Twitch.Shared.Configurations;
using Twitch.Shared.Repositories;
using TwitchAuthService.Models;

namespace TwitchAuthService.Repositories
{
    public class TwitchTokenRepository(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
        private readonly IMongoCollection<TwitchToken> _collection = mongoClientProvider.GetTypedCollection<TwitchToken>(mongoConfig.Value.CollectionName);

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
