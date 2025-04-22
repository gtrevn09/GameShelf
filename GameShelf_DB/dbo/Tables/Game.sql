CREATE TABLE [dbo].[Game] (
    [GameID]         INT             IDENTITY (1, 1) NOT NULL,
    [GameTitle]      NVARCHAR (200)  NOT NULL,
    [GameSummary]    NVARCHAR (2500) NOT NULL,
    [GameCoverImage] NVARCHAR (500)  NULL,
    [DateAdded]      DATETIME        NOT NULL,
    [DeveloperID]    INT             NULL,
    [PublisherID]    INT             NULL,
    [PlatformID]     INT             NULL,
    CONSTRAINT [PK_Game] PRIMARY KEY CLUSTERED ([GameID] ASC),
    CONSTRAINT [FK_Game_Developer] FOREIGN KEY ([DeveloperID]) REFERENCES [dbo].[Developer] ([DeveloperID]),
    CONSTRAINT [FK_Game_Platform] FOREIGN KEY ([PlatformID]) REFERENCES [dbo].[Platform] ([PlatformID]),
    CONSTRAINT [FK_Game_Publisher] FOREIGN KEY ([PublisherID]) REFERENCES [dbo].[Publisher] ([PublisherID])
);

