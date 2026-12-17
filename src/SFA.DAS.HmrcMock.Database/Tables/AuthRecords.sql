CREATE TABLE [dbo].[AuthRecords]
(
    [Id]            NCHAR(24)        NOT NULL,
    [AccessToken]   NVARCHAR(200)    NOT NULL,
    [RefreshToken]  NVARCHAR(200)    NOT NULL,
    [GatewayId]     NVARCHAR(200)    NOT NULL,
    [Scope]         NVARCHAR(200)    NOT NULL,
    [ExpiresIn]     BIGINT           NOT NULL,
    [CreatedAt]     DATETIME2(3)     NOT NULL,
    [RefreshedAt]   DATETIME2(3)     NULL,
    [ClientId]      NVARCHAR(200)    NULL,
    [Privileged]    BIT              NOT NULL,
    CONSTRAINT [PK_AuthRecords] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_AuthRecords_AccessToken] UNIQUE ([AccessToken]),
    CONSTRAINT [UQ_AuthRecords_RefreshToken] UNIQUE ([RefreshToken])
);
