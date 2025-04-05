CREATE TABLE [dbo].[Developer] (
    [DeveloperID]       INT            IDENTITY (1, 1) NOT NULL,
    [DeveloperName]     NVARCHAR (50)  NOT NULL,
    [DeveloperLocation] NVARCHAR (50)  NULL,
    [DeveloperEmail]    NVARCHAR (500) NULL,
    [FoundedYear]       INT            NULL,
    CONSTRAINT [PK__Develope__DE084CD1059FE505] PRIMARY KEY CLUSTERED ([DeveloperID] ASC)
);

