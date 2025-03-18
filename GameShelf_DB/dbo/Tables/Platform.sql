CREATE TABLE [dbo].[Platform] (
    [PlatformID]           INT            IDENTITY (1, 1) NOT NULL,
    [PlatformName]         NVARCHAR (100) NOT NULL,
    [PlatformManufacturer] NVARCHAR (500) NOT NULL,
    [PlatformYearFounded]  INT            NOT NULL,
    CONSTRAINT [PK_Platforms] PRIMARY KEY CLUSTERED ([PlatformID] ASC)
);

