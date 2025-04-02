CREATE TABLE [dbo].[GameGenre] (
    [GameID]  INT NOT NULL,
    [GenreID] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([GameID] ASC, [GenreID] ASC),
    FOREIGN KEY ([GenreID]) REFERENCES [dbo].[Genre] ([GenreID]) ON DELETE CASCADE,
    CONSTRAINT [FK_GameGenre_Game] FOREIGN KEY ([GameID]) REFERENCES [dbo].[Game] ([GameID])
);

