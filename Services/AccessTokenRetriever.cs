using MongoDB.Driver;
using TwitchAuthService.Models;
using Twitch.Shared.Dtos;
using Twitch.Shared.Repositories;
using Twitch.Shared.Configurations;
using Microsoft.Extensions.Options;

namespace TwitchAuthService.Services
{
    public class AccessTokenRetriever(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
        private readonly IMongoCollection<TwitchToken> _collection = mongoClientProvider.GetTypedCollection<TwitchToken>(mongoConfig.Value.CollectionName);

        public async Task<AccessTokenDTO?> GetAccessTokenAsync()
        {

            var projection = Builders<TwitchToken>.Projection
                .Expression(document => new AccessTokenDTO {AccessToken = document.AccessToken });

            return await _collection
                .Find(FilterDefinition<TwitchToken>.Empty)
                .Project(projection)
                .FirstOrDefaultAsync();
        }
    }
}
