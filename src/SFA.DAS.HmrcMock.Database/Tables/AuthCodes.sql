CREATE TABLE [dbo].[AuthCodes]
(
    [Id]                 INT IDENTITY(1,1) NOT NULL,
    [AuthorizationCode]  NVARCHAR(200)     NOT NULL,
    [GatewayId]          NVARCHAR(200)     NOT NULL,
    [RedirectUri]        NVARCHAR(2000)    NOT NULL,
    [CreatedAt]          DATETIME2(3)      NOT NULL,
    [Scope]              NVARCHAR(200)     NOT NULL,
    [ClientId]           NVARCHAR(200)     NULL,
    [ExpiresIn]          BIGINT            NOT NULL,
    CONSTRAINT [PK_AuthCodes] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_AuthCodes_AuthorizationCode] UNIQUE ([AuthorizationCode])
);
