CREATE TABLE [dbo].[Review] (
    [ReviewID]   INT             IDENTITY (1, 1) NOT NULL,
    [ReviewText] NVARCHAR (4000) NULL,
    [ReviewDate] DATETIME        NOT NULL,
    [Rating]     TINYINT         NOT NULL,
    CONSTRAINT [PK_GameReview] PRIMARY KEY CLUSTERED ([ReviewID] ASC)
);

