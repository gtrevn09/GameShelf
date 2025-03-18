/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/
SET IDENTITY_INSERT [dbo].[Genre] ON 
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (1, N'Action')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (2, N'Adventure')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (3, N'RPG')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (4, N'FPS')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (5, N'Strategy')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (6, N'Simulation')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (7, N'Sports')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (8, N'Racing')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (9, N'Survival')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (10, N'Horror')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (11, N'Multiplayer')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (12, N'Open World')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (13, N'Puzzle')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (14, N'Platformer')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (15, N'Fighting')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (16, N'MMORPG')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (17, N'Stealth')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (18, N'Turn-Based')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (19, N'Rogue-like')
GO
INSERT [dbo].[Genre] ([GenreID], [GenreName]) VALUES (20, N'VR')
GO
SET IDENTITY_INSERT [dbo].[Genre] OFF
GO
SET IDENTITY_INSERT [dbo].[Platform] ON 
GO
INSERT [dbo].[Platform] ([PlatformID], [PlatformName], [PlatformManufacturer], [PlatformYearFounded]) VALUES (1, N'PlayStation', N'Sony', 1994)
GO
INSERT [dbo].[Platform] ([PlatformID], [PlatformName], [PlatformManufacturer], [PlatformYearFounded]) VALUES (2, N'Xbox', N'Microsoft', 2001)
GO
INSERT [dbo].[Platform] ([PlatformID], [PlatformName], [PlatformManufacturer], [PlatformYearFounded]) VALUES (3, N'Nintendo', N'Nintendo', 1889)
GO
SET IDENTITY_INSERT [dbo].[Platform] OFF
GO
SET IDENTITY_INSERT [dbo].[Console] ON 
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (1, N'PlayStation 5', N'Sony', 2020, 1)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (2, N'PlayStation 4', N'Sony', 2013, 1)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (3, N'PlayStation 3', N'Sony', 2006, 1)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (4, N'PlayStation 2', N'Sony', 2000, 1)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (5, N'PlayStation Portable (PSP)', N'Sony', 2004, 1)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (6, N'PlayStation Vita', N'Sony', 2011, 1)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (7, N'Xbox Series X', N'Microsoft', 2020, 2)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (8, N'Xbox Series S', N'Microsoft', 2020, 2)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (9, N'Xbox One', N'Microsoft', 2013, 2)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (10, N'Xbox 360', N'Microsoft', 2005, 2)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (11, N'Xbox', N'Microsoft', 2001, 2)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (12, N'Nintendo Switch', N'Nintendo', 2017, 3)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (13, N'Nintendo Switch OLED', N'Nintendo', 2021, 3)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (14, N'Nintendo Wii U', N'Nintendo', 2012, 3)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (15, N'Nintendo Wii', N'Nintendo', 2006, 3)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (16, N'Nintendo 3DS', N'Nintendo', 2011, 3)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (17, N'Nintendo DS', N'Nintendo', 2004, 3)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (18, N'GameCube', N'Nintendo', 2001, 3)
GO
INSERT [dbo].[Console] ([ConsoleID], [ConsoleName], [ConsoleManufacturer], [ConsoleReleaseYear], [PlatformID]) VALUES (19, N'Nintendo 64', N'Nintendo', 1996, 3)
GO
SET IDENTITY_INSERT [dbo].[Console] OFF
GO
