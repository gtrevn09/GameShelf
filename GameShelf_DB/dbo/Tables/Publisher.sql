CREATE TABLE [dbo].[Publisher] (
    [PublisherID]          INT             IDENTITY (1, 1) NOT NULL,
    [PublisherName]        NVARCHAR (250)  NOT NULL,
    [PublisherDescription] NVARCHAR (2500) NULL,
    [PublisherAddress]     NVARCHAR (200)  NULL,
    [PublisherWebsite]     NVARCHAR (500)  NULL,
    [PublisherPhone]       NVARCHAR (50)   NULL,
    [PublisherEmail]       NVARCHAR (500)  NULL,
    CONSTRAINT [PK__GamePubl__4C657E4B94B261EC] PRIMARY KEY CLUSTERED ([PublisherID] ASC)
);

