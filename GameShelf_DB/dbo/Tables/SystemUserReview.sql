CREATE TABLE [dbo].[SystemUserReview] (
    [SystemUserID] INT NOT NULL,
    [ReviewID]     INT NOT NULL,
    CONSTRAINT [PK_SystemUserReview] PRIMARY KEY CLUSTERED ([SystemUserID] ASC, [ReviewID] ASC),
    CONSTRAINT [FK_SystemUserReview_SystemUser] FOREIGN KEY ([SystemUserID]) REFERENCES [dbo].[SystemUser] ([SystemUserID]),
    CONSTRAINT [FK_SystemUserReview_SystemUserReview] FOREIGN KEY ([ReviewID]) REFERENCES [dbo].[Review] ([ReviewID])
);

