CREATE TABLE [dbo].[SystemUserWishList] (
    [SystemUserID] INT NOT NULL,
    [WishListID]   INT NOT NULL,
    CONSTRAINT [PK_SystemUserWishList] PRIMARY KEY CLUSTERED ([SystemUserID] ASC, [WishListID] ASC),
    CONSTRAINT [FK_SystemUserWishList_SystemUser] FOREIGN KEY ([SystemUserID]) REFERENCES [dbo].[SystemUser] ([SystemUserID]),
    CONSTRAINT [FK_SystemUserWishList_UserWishList] FOREIGN KEY ([WishListID]) REFERENCES [dbo].[UserWishList] ([WishListID])
);

