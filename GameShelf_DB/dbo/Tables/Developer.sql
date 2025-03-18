CREATE TABLE [dbo].[Developer] (
    [DeveloperID]       INT            IDENTITY (1, 1) NOT NULL,
    [DeveloperName]     NVARCHAR (50)  NOT NULL,
    [DeveloperLocation] NVARCHAR (50)  NOT NULL,
    [DeveloperEmail]    NVARCHAR (500) NULL,
    [FoundedYear]       INT            NOT NULL,
    [PublisherID]       INT            NOT NULL,
    [GameID]            INT            NOT NULL,
    CONSTRAINT [PK__Develope__DE084CD1059FE505] PRIMARY KEY CLUSTERED ([DeveloperID] ASC),
    CONSTRAINT [FK_Developer_Game] FOREIGN KEY ([GameID]) REFERENCES [dbo].[Game] ([GameID]),
    CONSTRAINT [FK_Developer_GamePublisher] FOREIGN KEY ([PublisherID]) REFERENCES [dbo].[GamePublisher] ([PublisherID])
);

