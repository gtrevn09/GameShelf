CREATE TABLE [dbo].[UserWishList] (
    [WishListID]   INT        IDENTITY (1, 1) NOT NULL,
    [AddedAt]      DATETIME   NULL,
    [GameID]       INT        NULL,
    [SystemUserID] NCHAR (10) NULL,
    CONSTRAINT [PK_UserWishList] PRIMARY KEY CLUSTERED ([WishListID] ASC)
);

