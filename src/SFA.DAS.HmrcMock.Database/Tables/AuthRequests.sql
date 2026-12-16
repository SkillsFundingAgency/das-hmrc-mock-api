CREATE TABLE [dbo].[AuthRequests]
(
    [Id]            NCHAR(24)        NOT NULL,
    [Scope]         NVARCHAR(200)    NOT NULL,
    [ClientId]      NVARCHAR(200)    NULL,
    [RedirectUri]   NVARCHAR(2000)   NOT NULL,
    [CreationDate]  DATETIME2(3)     NOT NULL,
    CONSTRAINT [PK_AuthRequests] PRIMARY KEY CLUSTERED ([Id])
);
