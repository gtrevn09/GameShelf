CREATE TABLE [dbo].[UserList] (
    [UserListID]   INT      NOT NULL,
    [AddedAt]      DATETIME NOT NULL,
    [IsCompleted]  BIT      NOT NULL,
    [GameID]       INT      NOT NULL,
    [SystemUserID] INT      NOT NULL,
    CONSTRAINT [PK_UserList] PRIMARY KEY CLUSTERED ([UserListID] ASC),
    CONSTRAINT [FK_UserList_Game] FOREIGN KEY ([GameID]) REFERENCES [dbo].[Game] ([GameID]),
    CONSTRAINT [FK_UserList_SystemUser] FOREIGN KEY ([SystemUserID]) REFERENCES [dbo].[SystemUser] ([SystemUserID])
);

