CREATE TABLE [dbo].[GameReviews] (
    [ReviewID]     INT             IDENTITY (1, 1) NOT NULL,
    [ReviewText]   NVARCHAR (4000) NULL,
    [ReviewDate]   DATETIME        NOT NULL,
    [Rating]       TINYINT         NOT NULL,
    [SystemUserID] INT             NOT NULL,
    [GameID]       INT             NOT NULL,
    CONSTRAINT [FK_GameReviews_Game] FOREIGN KEY ([GameID]) REFERENCES [dbo].[Game] ([GameID]),
    CONSTRAINT [FK_GameReviews_SystemUser] FOREIGN KEY ([SystemUserID]) REFERENCES [dbo].[SystemUser] ([SystemUserID])
);

