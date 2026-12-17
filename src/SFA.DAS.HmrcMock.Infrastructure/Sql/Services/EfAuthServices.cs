using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SFA.DAS.HmrcMock.Application.Services;
using SFA.DAS.HmrcMock.Infrastructure.Sql.Entities;
using ClientApplication = SFA.DAS.HmrcMock.Application.Services.Application;

namespace SFA.DAS.HmrcMock.Infrastructure.Sql.Services;

[ExcludeFromCodeCoverage]
public class EfClientService(HmrcMockDbContext db) : IClientService
{
    public async Task<ClientApplication> GetById(string? clientId)
    {
        if (clientId == null) return null!;
        var row = await db.Applications.AsNoTracking().FirstOrDefaultAsync(a => a.ClientId == clientId);
        return row == null
            ? null!
            : new ClientApplication
            {
                Id = ObjectId.Empty,
                Name = row.Name,
                ApplicationId = row.ApplicationId,
                ClientId = row.ClientId,
                ClientSecret = row.ClientSecret,
                ServerToken = row.ServerToken,
                PrivilegedAccess = row.PrivilegedAccess
            };
    }
}

[ExcludeFromCodeCoverage]
public class EfScopeService(HmrcMockDbContext db) : IScopeService
{
    public async Task<Scope> GetByName(string name)
    {
        var row = await db.Scopes.AsNoTracking().FirstOrDefaultAsync(s => s.Name == name);
        return row == null ? null! : new Scope { Id = row.Id.ToString(), Name = row.Name };
    }
}

[ExcludeFromCodeCoverage]
public class EfAuthRequestService(HmrcMockDbContext db) : IAuthRequestService
{
    public async Task<string> Save(AuthRequest authRequest)
    {
        authRequest.Id = ObjectId.GenerateNewId();
        db.AuthRequests.Add(new AuthRequestEntity
        {
            Id = authRequest.Id.ToString(),
            Scope = authRequest.Scope,
            ClientId = authRequest.ClientId,
            RedirectUri = authRequest.RedirectUri,
            CreationDate = authRequest.CreationDate
        });
        await db.SaveChangesAsync();
        return authRequest.Id.ToString();
    }

    public async Task<AuthRequest> Get(string id)
    {
        var row = await db.AuthRequests.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
        return row == null ? null! : Map(row);
    }

    public async Task<AuthRequest> Delete(string id)
    {
        var row = await db.AuthRequests.FirstOrDefaultAsync(r => r.Id == id);
        if (row == null) return null!;

        var deleted = Map(row);
        db.AuthRequests.Remove(row);
        await db.SaveChangesAsync();
        return deleted;
    }

    private static AuthRequest Map(AuthRequestEntity row) => new()
    {
        Id = ObjectId.Parse(row.Id),
        Scope = row.Scope,
        ClientId = row.ClientId,
        RedirectUri = row.RedirectUri,
        CreationDate = row.CreationDate
    };
}

[ExcludeFromCodeCoverage]
public class EfAuthCodeService(HmrcMockDbContext db) : IAuthCodeService
{
    public async Task<AuthCodeRow> Find(string code)
    {
        var row = await db.AuthCodes.AsNoTracking().FirstOrDefaultAsync(c => c.AuthorizationCode == code);
        return row == null ? null! : Map(row);
    }

    public async Task<int> Delete(string code)
    {
        var row = await db.AuthCodes.FirstOrDefaultAsync(c => c.AuthorizationCode == code);
        if (row == null) return 0;

        db.AuthCodes.Remove(row);
        return await db.SaveChangesAsync();
    }

    public async Task<int> Insert(AuthCodeRow authCode)
    {
        db.AuthCodes.Add(new AuthCodeEntity
        {
            AuthorizationCode = authCode.AuthorizationCode,
            GatewayId = authCode.GatewayUserId,
            RedirectUri = authCode.RedirectUri,
            CreatedAt = authCode.IssueDateTime,
            Scope = authCode.Scope,
            ClientId = authCode.ClientId,
            ExpiresIn = authCode.ExpirationSeconds
        });
        await db.SaveChangesAsync();
        return 1;
    }

    private static AuthCodeRow Map(AuthCodeEntity row) => new()
    {
        Id = ObjectId.Empty,
        AuthorizationCode = row.AuthorizationCode,
        GatewayUserId = row.GatewayId,
        RedirectUri = row.RedirectUri,
        IssueDateTime = row.CreatedAt,
        Scope = row.Scope,
        ClientId = row.ClientId,
        ExpirationSeconds = row.ExpiresIn
    };
}

[ExcludeFromCodeCoverage]
public class EfAuthRecordService(HmrcMockDbContext db) : IAuthRecordService
{
    public async Task<int> Insert(AuthRecord authRecord)
    {
        authRecord.Id = ObjectId.GenerateNewId();
        db.AuthRecords.Add(new AuthRecordEntity
        {
            Id = authRecord.Id.ToString(),
            AccessToken = authRecord.AccessToken,
            RefreshToken = authRecord.RefreshToken,
            GatewayId = authRecord.GatewayId,
            Scope = authRecord.Scope,
            ExpiresIn = authRecord.ExpiresIn,
            CreatedAt = authRecord.CreatedAt,
            RefreshedAt = authRecord.RefreshedAt,
            ClientId = authRecord.ClientId,
            Privileged = authRecord.Privileged
        });
        await db.SaveChangesAsync();
        return 1;
    }

    public async Task<int> Update(AuthRecord authRecord)
    {
        var id = authRecord.Id.ToString();
        var row = await db.AuthRecords.FirstOrDefaultAsync(r => r.Id == id);
        if (row == null) return 0;

        row.AccessToken = authRecord.AccessToken;
        row.RefreshToken = authRecord.RefreshToken;
        row.GatewayId = authRecord.GatewayId;
        row.Scope = authRecord.Scope;
        row.ExpiresIn = authRecord.ExpiresIn;
        row.CreatedAt = authRecord.CreatedAt;
        row.RefreshedAt = authRecord.RefreshedAt;
        row.ClientId = authRecord.ClientId;
        row.Privileged = authRecord.Privileged;

        return await db.SaveChangesAsync();
    }

    public async Task<AuthRecord> Find(string accessToken)
    {
        var row = await db.AuthRecords.AsNoTracking().FirstOrDefaultAsync(r => r.AccessToken == accessToken);
        return row == null ? null! : Map(row);
    }

    public async Task<AuthRecord> FindByRefreshToken(string refreshToken)
    {
        var row = await db.AuthRecords.AsNoTracking().FirstOrDefaultAsync(r => r.RefreshToken == refreshToken);
        return row == null ? null! : Map(row);
    }

    private static AuthRecord Map(AuthRecordEntity row) => new()
    {
        Id = ObjectId.Parse(row.Id),
        AccessToken = row.AccessToken,
        RefreshToken = row.RefreshToken,
        GatewayId = row.GatewayId,
        Scope = row.Scope,
        ExpiresIn = row.ExpiresIn,
        CreatedAt = row.CreatedAt,
        RefreshedAt = row.RefreshedAt,
        ClientId = row.ClientId,
        Privileged = row.Privileged
    };
}
