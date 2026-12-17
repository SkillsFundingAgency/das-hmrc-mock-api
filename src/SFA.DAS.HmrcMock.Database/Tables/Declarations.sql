CREATE TABLE [dbo].[Declarations]
(
    [Id]                      INT IDENTITY(1,1) NOT NULL,
    [EmpRef]                  NVARCHAR(50)      NOT NULL,
    [DeclarationId]           BIGINT            NOT NULL,
    [SubmissionTime]          DATETIME2(3)      NOT NULL,
    [PayrollYear]             NVARCHAR(10)      NOT NULL,
    [PayrollMonth]            INT               NOT NULL,
    [LevyDueYtd]              BIGINT            NOT NULL,
    [LevyAllowanceForFullYear] BIGINT           NOT NULL,
    CONSTRAINT [PK_Declarations] PRIMARY KEY CLUSTERED ([Id])
);

GO

CREATE NONCLUSTERED INDEX [IX_Declarations_EmpRef] ON [dbo].[Declarations] ([EmpRef]);
