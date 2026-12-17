IF NOT EXISTS (SELECT 1 FROM [dbo].[GatewayUsers] WHERE [GatewayId] = N'pa-user')
BEGIN
    INSERT INTO [dbo].[GatewayUsers] ([GatewayId], [Password], [EmpRef], [Name], [Require2SV])
    VALUES (N'pa-user', N'', N'000/PAUSER', N'pa-user', NULL);
END
