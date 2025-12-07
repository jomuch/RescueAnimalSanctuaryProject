IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Diets] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Diets] PRIMARY KEY ([Id])
);

CREATE TABLE [Animals] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Species] nvarchar(max) NOT NULL,
    [Breed] nvarchar(max) NULL,
    [Age] int NOT NULL,
    [Weight] float NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [ImageUrl] nvarchar(max) NULL,
    [DietId] int NOT NULL,
    CONSTRAINT [PK_Animals] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Animals_Diets_DietId] FOREIGN KEY ([DietId]) REFERENCES [Diets] ([Id]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Diets]'))
    SET IDENTITY_INSERT [Diets] ON;
INSERT INTO [Diets] ([Id], [Name])
VALUES (1, N'Carnivore'),
(2, N'Omnivore'),
(3, N'Herbivore');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Diets]'))
    SET IDENTITY_INSERT [Diets] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Age', N'Breed', N'Description', N'DietId', N'ImageUrl', N'Name', N'Species', N'Weight') AND [object_id] = OBJECT_ID(N'[Animals]'))
    SET IDENTITY_INSERT [Animals] ON;
INSERT INTO [Animals] ([Id], [Age], [Breed], [Description], [DietId], [ImageUrl], [Name], [Species], [Weight])
VALUES (1, 5, N'African Lion', N'Majestic king of the savannah.', 1, N'', N'Leo', N'Lion', 420.5E0),
(2, 8, N'Bengal Tiger', N'A powerful and solitary hunter.', 1, N'', N'Shere Khan', N'Tiger', 500.0E0),
(3, 10, N'Grizzly Bear', N'A friendly and gentle giant.', 2, N'', N'Baloo', N'Bear', 600.20000000000005E0),
(4, 15, N'American Alligator', N'A patient predator of the swamp.', 1, N'', N'Wally', N'Alligator', 550.79999999999995E0),
(5, 3, N'Capuchin', N'A clever and mischievous primate.', 3, N'', N'Abu', N'Monkey', 8.6999999999999993E0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Age', N'Breed', N'Description', N'DietId', N'ImageUrl', N'Name', N'Species', N'Weight') AND [object_id] = OBJECT_ID(N'[Animals]'))
    SET IDENTITY_INSERT [Animals] OFF;

CREATE INDEX [IX_Animals_DietId] ON [Animals] ([DietId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251018151635_InitialCreate', N'9.0.3');

COMMIT;
GO

