CREATE TABLE [dbo].[UserProfileMaster] (
    [UserId]             BIGINT         NOT NULL,
    [FirstName]          NVARCHAR (100) NOT NULL,
    [LastName]           NVARCHAR (100) NULL,
    [NickName]           NVARCHAR (100) NULL,
    [Gender]             INT            NOT NULL,
    [InterestedIn]       BIGINT         NULL,
    [City]               INT            NULL,
    [Country]            INT            NULL,
    [RelationshipStatus] INT            NULL,
    [Age]                INT            NULL,
    [DOB]                DATE           NULL,
    CONSTRAINT [PK_UserProfileMaster] PRIMARY KEY CLUSTERED ([UserId] ASC),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id])
);

