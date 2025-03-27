CREATE TABLE [dbo].[SystemUser] (
    [SystemUserID]           INT            IDENTITY (1, 1) NOT NULL,
    [SystemUserUserName]     NCHAR (50)     NOT NULL,
    [SystemUserFirstName]    NVARCHAR (50)  NOT NULL,
    [SystemUserLastName]     NVARCHAR (50)  NOT NULL,
    [SystemUserProfileImage] NVARCHAR (500) NULL,
    [SystemUserEmail]        NVARCHAR (200) NOT NULL,
    [SystemUserPassword]     NVARCHAR (100) NOT NULL,
    [LastLoginTime]          DATETIME       NULL,
    [WishListID]             INT            NULL,
    [UserListID]             INT            NULL,
    [ReviewID]               INT            NULL,
    CONSTRAINT [PK_SystemUser] PRIMARY KEY CLUSTERED ([SystemUserID] ASC),
    CONSTRAINT [FK_SystemUser_UserWishList] FOREIGN KEY ([WishListID]) REFERENCES [dbo].[UserWishList] ([WishListID])
);

