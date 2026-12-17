CREATE TABLE [dbo].[EmpRefs]
(
    [EmpRef]              NVARCHAR(50)  NOT NULL,
    [NameLine1]           NVARCHAR(200) NOT NULL,
    [LinkSelf]            NVARCHAR(200) NOT NULL,
    [LinkDeclarations]    NVARCHAR(200) NOT NULL,
    [LinkFractions]       NVARCHAR(200) NOT NULL,
    [LinkEmploymentCheck] NVARCHAR(200) NOT NULL,
    CONSTRAINT [PK_EmpRefs] PRIMARY KEY CLUSTERED ([EmpRef])
);
