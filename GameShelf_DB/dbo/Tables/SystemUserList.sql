CREATE TABLE [dbo].[SystemUserList] (
    [SystemUserID] INT NOT NULL,
    [UserListID]   INT NOT NULL,
    CONSTRAINT [PK_SystemUserList] PRIMARY KEY CLUSTERED ([SystemUserID] ASC, [UserListID] ASC),
    CONSTRAINT [FK_SystemUserList_SystemUser] FOREIGN KEY ([SystemUserID]) REFERENCES [dbo].[SystemUser] ([SystemUserID]),
    CONSTRAINT [FK_SystemUserList_UserList] FOREIGN KEY ([UserListID]) REFERENCES [dbo].[UserList] ([UserListID])
);

