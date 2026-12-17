CREATE TABLE [dbo].[GatewayUsers]
(
    [GatewayId]   NVARCHAR(200) NOT NULL,
    [Password]    NVARCHAR(200) NOT NULL,
    [EmpRef]      NVARCHAR(50)  NOT NULL,
    [Name]        NVARCHAR(200) NOT NULL,
    [Require2SV]  BIT           NULL,
    CONSTRAINT [PK_GatewayUsers] PRIMARY KEY CLUSTERED ([GatewayId])
);

GO

CREATE NONCLUSTERED INDEX [IX_GatewayUsers_EmpRef] ON [dbo].[GatewayUsers] ([EmpRef]);
