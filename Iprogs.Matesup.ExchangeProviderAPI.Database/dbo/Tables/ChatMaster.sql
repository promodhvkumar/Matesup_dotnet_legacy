CREATE TABLE [dbo].[ChatMaster] (
    [Id]           BIGINT          IDENTITY (1, 1) NOT NULL,
    [UserId]       BIGINT          NOT NULL,
    [ChatRoomId]   BIGINT          NOT NULL,
    [Message]      NVARCHAR (4000) NOT NULL,
    [SentOn]       DATETIME        NOT NULL,
    [MessageType]  INT             NOT NULL,
    [AttachmentId] BIGINT          NULL,
    CONSTRAINT [PK_ChatMaster] PRIMARY KEY CLUSTERED ([Id] ASC),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]),
    CONSTRAINT [FK__ChatMaste__ChatR__2A4B4B5E] FOREIGN KEY ([ChatRoomId]) REFERENCES [dbo].[ChatRoomMaster] ([Id])
);

