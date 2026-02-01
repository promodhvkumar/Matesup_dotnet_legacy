CREATE TABLE [dbo].[ChatRoomMaster] (
    [Id]              BIGINT         IDENTITY (1, 1) NOT NULL,
    [ChatRoomName]    NVARCHAR (200) NULL,
    [ChatRoomType]    INT            NOT NULL,
    [ChatRoomPrivacy] INT            NOT NULL,
    [CreatedBy]       BIGINT         NOT NULL,
    [RoomOwnerId]     BIGINT         NOT NULL,
    [CreatedOn]       DATETIME       NOT NULL,
    [IsActive]        BIT            CONSTRAINT [DF_ChatRoomMaster_IsActive] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_ChatRoomMaster] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK__ChatRoomM__Creat__2C3393D0] FOREIGN KEY ([CreatedBy]) REFERENCES [dbo].[AspNetUsers] ([Id]),
    CONSTRAINT [FK__ChatRoomM__RoomO__2D27B809] FOREIGN KEY ([RoomOwnerId]) REFERENCES [dbo].[AspNetUsers] ([Id])
);

