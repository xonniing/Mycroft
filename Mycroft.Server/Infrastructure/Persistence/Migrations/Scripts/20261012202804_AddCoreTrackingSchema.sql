BEGIN TRANSACTION;
ALTER TABLE [Users] ADD CONSTRAINT [AK_Users_Id_OrganizationId] UNIQUE ([Id], [OrganizationId]);

ALTER TABLE [Tasks] ADD CONSTRAINT [AK_Tasks_Id_OrganizationId] UNIQUE ([Id], [OrganizationId]);

CREATE TABLE [Comments] (
    [Id] uniqueidentifier NOT NULL,
    [TaskId] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_Comments] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Comments_Id_OrganizationId] UNIQUE ([Id], [OrganizationId]),
    CONSTRAINT [FK_Comments_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([Id]),
    CONSTRAINT [FK_Comments_Tasks_TaskId_OrganizationId] FOREIGN KEY ([TaskId], [OrganizationId]) REFERENCES [Tasks] ([Id], [OrganizationId]),
    CONSTRAINT [FK_Comments_Users_UserId_OrganizationId] FOREIGN KEY ([UserId], [OrganizationId]) REFERENCES [Users] ([Id], [OrganizationId])
);

CREATE TABLE [TimeEntries] (
    [Id] uniqueidentifier NOT NULL,
    [TaskId] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [StartTime] datetime2 NOT NULL,
    [EndTime] datetime2 NOT NULL,
    [DurationMinutes] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_TimeEntries] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TimeEntries_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([Id]),
    CONSTRAINT [FK_TimeEntries_Tasks_TaskId_OrganizationId] FOREIGN KEY ([TaskId], [OrganizationId]) REFERENCES [Tasks] ([Id], [OrganizationId]),
    CONSTRAINT [FK_TimeEntries_Users_UserId_OrganizationId] FOREIGN KEY ([UserId], [OrganizationId]) REFERENCES [Users] ([Id], [OrganizationId])
);

CREATE TABLE [UserAbsence] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [StartDate] date NOT NULL,
    [EndDate] date NOT NULL,
    [AbsenceType] tinyint NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_UserAbsence] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserAbsence_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([Id]),
    CONSTRAINT [FK_UserAbsence_Users_UserId_OrganizationId] FOREIGN KEY ([UserId], [OrganizationId]) REFERENCES [Users] ([Id], [OrganizationId])
);

CREATE TABLE [Attachments] (
    [Id] uniqueidentifier NOT NULL,
    [GuidName] nvarchar(100) NOT NULL,
    [OriginalName] nvarchar(255) NOT NULL,
    [MimeType] nvarchar(50) NOT NULL,
    [FileSize] int NOT NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [TaskId] uniqueidentifier NULL,
    [CommentId] uniqueidentifier NULL,
    CONSTRAINT [PK_Attachments] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Attachments_ExactlyOneParent] CHECK (([TaskId] IS NOT NULL AND [CommentId] IS NULL) OR ([TaskId] IS NULL AND [CommentId] IS NOT NULL)),
    CONSTRAINT [FK_Attachments_Comments_CommentId_OrganizationId] FOREIGN KEY ([CommentId], [OrganizationId]) REFERENCES [Comments] ([Id], [OrganizationId]),
    CONSTRAINT [FK_Attachments_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([Id]),
    CONSTRAINT [FK_Attachments_Tasks_TaskId_OrganizationId] FOREIGN KEY ([TaskId], [OrganizationId]) REFERENCES [Tasks] ([Id], [OrganizationId])
);

CREATE INDEX [IX_Attachments_CommentId_OrganizationId] ON [Attachments] ([CommentId], [OrganizationId]);

CREATE UNIQUE INDEX [IX_Attachments_GuidName] ON [Attachments] ([GuidName]);

CREATE INDEX [IX_Attachments_OrganizationId] ON [Attachments] ([OrganizationId]);

CREATE INDEX [IX_Attachments_TaskId_OrganizationId] ON [Attachments] ([TaskId], [OrganizationId]);

CREATE INDEX [IX_Comments_OrganizationId] ON [Comments] ([OrganizationId]);

CREATE INDEX [IX_Comments_TaskId_OrganizationId] ON [Comments] ([TaskId], [OrganizationId]);

CREATE INDEX [IX_Comments_UserId_OrganizationId] ON [Comments] ([UserId], [OrganizationId]);

CREATE INDEX [IDX_TimeEntries_Overlap] ON [TimeEntries] ([UserId], [StartTime], [EndTime]);

CREATE INDEX [IX_TimeEntries_OrganizationId] ON [TimeEntries] ([OrganizationId]);

CREATE INDEX [IX_TimeEntries_TaskId_OrganizationId] ON [TimeEntries] ([TaskId], [OrganizationId]);

CREATE INDEX [IX_TimeEntries_UserId_OrganizationId] ON [TimeEntries] ([UserId], [OrganizationId]);

CREATE INDEX [IX_UserAbsence_OrganizationId] ON [UserAbsence] ([OrganizationId]);

CREATE INDEX [IX_UserAbsence_UserId_OrganizationId] ON [UserAbsence] ([UserId], [OrganizationId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261012202804_AddCoreTrackingSchema', N'10.0.11');

COMMIT;
GO

