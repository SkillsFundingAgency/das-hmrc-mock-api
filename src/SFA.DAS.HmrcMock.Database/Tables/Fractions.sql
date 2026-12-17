CREATE TABLE [dbo].[Fractions]
(
    [Id]           INT IDENTITY(1,1) NOT NULL,
    [EmpRef]       NVARCHAR(50)      NOT NULL,
    [CalculatedAt] DATETIME2(3)      NOT NULL,
    [Region]       NVARCHAR(50)      NOT NULL,
    [Value]        NVARCHAR(20)      NOT NULL,
    CONSTRAINT [PK_Fractions] PRIMARY KEY CLUSTERED ([Id])
);

GO

CREATE NONCLUSTERED INDEX [IX_Fractions_EmpRef] ON [dbo].[Fractions] ([EmpRef]);
