CREATE TABLE [dbo].[ActiveUsers] (
    [UserId]     BIGINT   NOT NULL,
    [LastActive] DATETIME NOT NULL,
    CONSTRAINT [PK_ActiveUsers] PRIMARY KEY CLUSTERED ([UserId] ASC),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id])
);

