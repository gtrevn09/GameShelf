CREATE TABLE [dbo].[Console] (
    [ConsoleID]           INT            IDENTITY (1, 1) NOT NULL,
    [ConsoleName]         NVARCHAR (100) NOT NULL,
    [ConsoleManufacturer] NVARCHAR (500) NOT NULL,
    [ConsoleReleaseYear]  INT            NOT NULL,
    [PlatformID]          INT            NOT NULL,
    CONSTRAINT [PK_Console] PRIMARY KEY CLUSTERED ([ConsoleID] ASC),
    CONSTRAINT [FK_Console_Platform] FOREIGN KEY ([PlatformID]) REFERENCES [dbo].[Platform] ([PlatformID]) ON DELETE CASCADE
);

