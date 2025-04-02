CREATE TABLE [dbo].[GameReview] (
    [GameID]   INT NOT NULL,
    [ReviewID] INT NOT NULL,
    CONSTRAINT [PK_GameReview_1] PRIMARY KEY CLUSTERED ([GameID] ASC, [ReviewID] ASC),
    CONSTRAINT [FK_GameReview_Game] FOREIGN KEY ([GameID]) REFERENCES [dbo].[Game] ([GameID]),
    CONSTRAINT [FK_GameReview_Review] FOREIGN KEY ([ReviewID]) REFERENCES [dbo].[Review] ([ReviewID]) ON DELETE CASCADE
);

