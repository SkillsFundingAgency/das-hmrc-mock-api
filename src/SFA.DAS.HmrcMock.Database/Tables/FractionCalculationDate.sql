CREATE TABLE [dbo].[FractionCalculationDate]
(
    [Id]                    INT IDENTITY(1,1) NOT NULL,
    [LastCalculationDate]   DATETIME2(3)      NOT NULL,
    CONSTRAINT [PK_FractionCalculationDate] PRIMARY KEY CLUSTERED ([Id])
);
