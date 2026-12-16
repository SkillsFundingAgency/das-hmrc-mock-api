using System.Diagnostics.CodeAnalysis;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using SFA.DAS.HmrcMock.Application.Helpers;

namespace SFA.DAS.HmrcMock.Application.Services;

public interface IGatewayUserService
{
    Task<GatewayUserResponse?> ValidateAsync(string gatewayId, string password);
    Task<GatewayUserResponse> GetByGatewayIdAsync(string gatewayId);
    Task CreateGatewayUserAsync(string userId, string password);
}

[ExcludeFromCodeCoverage]
public class MongoGatewayUserService(IMongoDatabase database) 
    : BaseMongoService<GatewayUserResponse>(database, "gateway_users"), IGatewayUserService
{
    public async Task<GatewayUserResponse> GetByGatewayIdAsync(string gatewayId)
    {
        var filter = Builders<GatewayUserResponse>.Filter.Eq(u => u.GatewayID, gatewayId);
        return await FindOne(filter);
    }

    public async Task CreateGatewayUserAsync(string userId, string password)
    {
        var user = new GatewayUserResponse
        {
            GatewayID = userId,
            Name = userId,
            Password = password,
            Empref = EmpRefAssignment.For(userId)
        };

        await CreateOne(user);
    }

    public async Task<GatewayUserResponse> GetByEmprefAsync(string empref)
    {
        var filter = Builders<GatewayUserResponse>.Filter.Eq(u => u.Empref, empref);
        return await FindOne(filter);
    }

    public async Task<GatewayUserResponse?> ValidateAsync(string gatewayId, string password)
    {
        var filter = Builders<GatewayUserResponse>.Filter.Eq(u => u.GatewayID, gatewayId) &
                     Builders<GatewayUserResponse>.Filter.Eq(u => u.Password, password);
        var user = await _collection.Find(filter).FirstOrDefaultAsync();

        return user;
    }
    
}

[BsonIgnoreExtraElements]
public class GatewayUserResponse
{
    [BsonElement("gatewayID")]
    public string GatewayID { get; set; }

    [BsonElement("password")]
    public string Password { get; set; }

    [BsonElement("empref")]
    public string Empref { get; set; }

    [BsonElement("name")]
    public string Name { get; set; }

    [BsonElement("require2SV")]
    public bool? Require2SV { get; set; }
}