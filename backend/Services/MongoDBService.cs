using MongoDB.Driver;
using MiniChatGPT.Models;

namespace MiniChatGPT.Services
{
    public class MongoDBService
    {
        private readonly IMongoCollection<ChatMessage> _messages;
        private readonly IMongoCollection<ChatSession> _sessions;

        public MongoDBService(IConfiguration configuration)
        {
            var connectionString = configuration["MONGODB_CONNECTION_STRING"] ?? "mongodb://localhost:27017";
            var databaseName = configuration["MONGODB_DATABASE"] ?? "minigpt";
            
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            
            _messages = database.GetCollection<ChatMessage>("messages");
            _sessions = database.GetCollection<ChatSession>("sessions");
        }

        public async Task<List<ChatMessage>> GetMessagesBySessionIdAsync(string sessionId)
        {
            return await _messages.Find(m => m.SessionId == sessionId)
                                 .SortBy(m => m.Timestamp)
                                 .ToListAsync();
        }

        public async Task<ChatMessage> SaveMessageAsync(ChatMessage message)
        {
            await _messages.InsertOneAsync(message);
            return message;
        }

        public async Task<List<ChatSession>> GetAllSessionsAsync()
        {
            return await _sessions.Find(_ => true)
                                 .SortByDescending(s => s.LastActivity)
                                 .ToListAsync();
        }

        public async Task<ChatSession> GetSessionByIdAsync(string sessionId)
        {
            return await _sessions.Find(s => s.SessionId == sessionId).FirstOrDefaultAsync();
        }

        public async Task<ChatSession> CreateSessionAsync(ChatSession session)
        {
            await _sessions.InsertOneAsync(session);
            return session;
        }

        public async Task UpdateSessionAsync(ChatSession session)
        {
            var filter = Builders<ChatSession>.Filter.Eq(s => s.SessionId, session.SessionId);
            var update = Builders<ChatSession>.Update
                .Set(s => s.LastActivity, session.LastActivity)
                .Set(s => s.MessageCount, session.MessageCount)
                .Set(s => s.Title, session.Title);
            
            await _sessions.UpdateOneAsync(filter, update);
        }

        public async Task DeleteSessionAsync(string sessionId)
        {
            await _sessions.DeleteOneAsync(s => s.SessionId == sessionId);
            await _messages.DeleteManyAsync(m => m.SessionId == sessionId);
        }
    }
}
