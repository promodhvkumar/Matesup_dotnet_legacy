CREATE TABLE [dbo].[ChatRoomUserMapping] (
    [Id]         BIGINT NOT NULL,
    [ChatRoomId] BIGINT NOT NULL,
    [UserId]     BIGINT NOT NULL,
    CONSTRAINT [PK_ChatRoomUserMapping] PRIMARY KEY CLUSTERED ([Id] ASC),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]),
    CONSTRAINT [FK__ChatRoomU__ChatR__2F10007B] FOREIGN KEY ([ChatRoomId]) REFERENCES [dbo].[ChatRoomMaster] ([Id])
);

