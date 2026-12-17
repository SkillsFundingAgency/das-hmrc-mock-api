CREATE TABLE [dbo].[Scopes]
(
    [Id]    INT IDENTITY(1,1) NOT NULL,
    [Name]  NVARCHAR(200)     NOT NULL,
    CONSTRAINT [PK_Scopes] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_Scopes_Name] UNIQUE ([Name])
);
