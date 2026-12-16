CREATE TABLE [dbo].[Applications]
(
    [Id]                 INT IDENTITY(1,1) NOT NULL,
    [Name]               NVARCHAR(200)     NOT NULL,
    [ApplicationId]      NVARCHAR(200)     NOT NULL,
    [ClientId]           NVARCHAR(200)     NOT NULL,
    [ClientSecret]       NVARCHAR(200)     NOT NULL,
    [ServerToken]        NVARCHAR(200)     NOT NULL,
    [PrivilegedAccess]   BIT               NOT NULL,
    CONSTRAINT [PK_Applications] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_Applications_ClientId] UNIQUE ([ClientId])
);
