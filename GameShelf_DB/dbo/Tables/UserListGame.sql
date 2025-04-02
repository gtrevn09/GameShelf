CREATE TABLE [dbo].[UserListGame] (
    [GameID]     INT NOT NULL,
    [UserListID] INT NOT NULL,
    CONSTRAINT [PK_UserListGame] PRIMARY KEY CLUSTERED ([GameID] ASC, [UserListID] ASC),
    CONSTRAINT [FK_UserListGame_Game] FOREIGN KEY ([GameID]) REFERENCES [dbo].[Game] ([GameID]),
    CONSTRAINT [FK_UserListGame_UserList] FOREIGN KEY ([UserListID]) REFERENCES [dbo].[UserList] ([UserListID])
);

