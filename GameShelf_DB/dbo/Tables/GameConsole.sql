CREATE TABLE [dbo].[GameConsole] (
    [GameID]    INT NOT NULL,
    [ConsoleID] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([GameID] ASC, [ConsoleID] ASC),
    CONSTRAINT [FK_GameConsole_Console] FOREIGN KEY ([ConsoleID]) REFERENCES [dbo].[Console] ([ConsoleID]),
    CONSTRAINT [FK_GameConsole_Game] FOREIGN KEY ([GameID]) REFERENCES [dbo].[Game] ([GameID])
);

