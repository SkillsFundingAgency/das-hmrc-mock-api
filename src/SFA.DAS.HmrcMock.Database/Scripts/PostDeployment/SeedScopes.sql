IF NOT EXISTS (SELECT 1 FROM [dbo].[Scopes] WHERE [Name] = N'read:apprenticeship-levy')
BEGIN
    INSERT INTO [dbo].[Scopes] ([Name])
    VALUES (N'read:apprenticeship-levy');
END
