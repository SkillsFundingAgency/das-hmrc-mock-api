IF N'$(PrivilegedClientId)' <> N'' AND NOT EXISTS (SELECT 1 FROM [dbo].[Applications] WHERE [ClientId] = N'$(PrivilegedClientId)')
BEGIN
    INSERT INTO [dbo].[Applications] ([Name], [ApplicationId], [ClientId], [ClientSecret], [ServerToken], [PrivilegedAccess])
    VALUES (N'Token service privileged client', N'$(PrivilegedClientId)', N'$(PrivilegedClientId)', N'', N'', 1);
END

IF N'$(AccountsClientId)' <> N'' AND NOT EXISTS (SELECT 1 FROM [dbo].[Applications] WHERE [ClientId] = N'$(AccountsClientId)')
BEGIN
    INSERT INTO [dbo].[Applications] ([Name], [ApplicationId], [ClientId], [ClientSecret], [ServerToken], [PrivilegedAccess])
    VALUES (N'Employer Accounts client', N'$(AccountsClientId)', N'$(AccountsClientId)', N'', N'', 1);
END
