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
SET IDENTITY_INSERT [dbo].[Publisher] ON 
GO
INSERT [dbo].[Publisher] ([PublisherID], [PublisherName], [PublisherDescription], [PublisherAddress], [PublisherWebsite], [PublisherPhone], [PublisherEmail]) VALUES (1, N'Nintendo', N'Japanese multinational consumer electronics and video game company.', N'Kyoto, Japan', N'https://www.nintendo.com', N'+81 75-662-9600', N'support@nintendo.co.jp')
GO
INSERT [dbo].[Publisher] ([PublisherID], [PublisherName], [PublisherDescription], [PublisherAddress], [PublisherWebsite], [PublisherPhone], [PublisherEmail]) VALUES (2, N'Rockstar Games', N'American video game publisher known for the Grand Theft Auto series.', N'New York City, USA', N'https://www.rockstargames.com', N'+1 212-334-6633', N'info@rockstargames.com')
GO
INSERT [dbo].[Publisher] ([PublisherID], [PublisherName], [PublisherDescription], [PublisherAddress], [PublisherWebsite], [PublisherPhone], [PublisherEmail]) VALUES (3, N'CD Projekt', N'Polish video game publisher known for The Witcher series.', N'Warsaw, Poland', N'https://www.cdprojekt.com', N'+48 22 519 6900', N'contact@cdprojekt.com')
GO
INSERT [dbo].[Publisher] ([PublisherID], [PublisherName], [PublisherDescription], [PublisherAddress], [PublisherWebsite], [PublisherPhone], [PublisherEmail]) VALUES (4, N'Ubisoft', N'French video game company known for Assassin''s Creed and Far Cry.', N'Montreuil, France', N'https://www.ubisoft.com', N'+33 1 48 18 50 00', N'support@ubisoft.com')
GO
INSERT [dbo].[Publisher] ([PublisherID], [PublisherName], [PublisherDescription], [PublisherAddress], [PublisherWebsite], [PublisherPhone], [PublisherEmail]) VALUES (5, N'Valve Corporation', N'American video game developer and digital distribution company.', N'Bellevue, USA', N'https://www.valvesoftware.com', N'+1 425-889-9642', N'support@valvesoftware.com')
GO
INSERT [dbo].[Publisher] ([PublisherID], [PublisherName], [PublisherDescription], [PublisherAddress], [PublisherWebsite], [PublisherPhone], [PublisherEmail]) VALUES (6, N'Bandai Namco Entertainment', N'Japanese video game publisher and developer.', N'Tokyo, Japan', N'https://www.bandainamcoent.com', N'+81 3-6744-9900', N'support@bandainamco.co.jp')
GO
INSERT [dbo].[Publisher] ([PublisherID], [PublisherName], [PublisherDescription], [PublisherAddress], [PublisherWebsite], [PublisherPhone], [PublisherEmail]) VALUES (7, N'Square Enix', N'Japanese video game and entertainment conglomerate.', N'Tokyo, Japan', N'https://www.square-enix.com', N'+81 3-6897-8000', N'info@square-enix.com')
GO
INSERT [dbo].[Publisher] ([PublisherID], [PublisherName], [PublisherDescription], [PublisherAddress], [PublisherWebsite], [PublisherPhone], [PublisherEmail]) VALUES (8, N'Capcom', N'Japanese video game developer and publisher known for Resident Evil.', N'Osaka, Japan', N'https://www.capcom.co.jp', N'+81 6-6920-3601', N'info@capcom.co.jp')
GO
INSERT [dbo].[Publisher] ([PublisherID], [PublisherName], [PublisherDescription], [PublisherAddress], [PublisherWebsite], [PublisherPhone], [PublisherEmail]) VALUES (9, N'Electronic Arts', N'American video game company known for sports and action titles.', N'Redwood City, USA', N'https://www.ea.com', N'+1 650-628-1500', N'support@ea.com')
GO
INSERT [dbo].[Publisher] ([PublisherID], [PublisherName], [PublisherDescription], [PublisherAddress], [PublisherWebsite], [PublisherPhone], [PublisherEmail]) VALUES (10, N'Activision', N'American video game publisher known for Call of Duty.', N'Santa Monica, USA', N'https://www.activision.com', N'+1 310-255-2000', N'info@activision.com')
GO
SET IDENTITY_INSERT [dbo].[Publisher] OFF
GO
SET IDENTITY_INSERT [dbo].[Developer] ON 
GO
INSERT [dbo].[Developer] ([DeveloperID], [DeveloperName], [DeveloperLocation], [DeveloperEmail], [FoundedYear]) VALUES (1, N'Nintendo', N'Kyoto, Japan', N'contact@nintendo.co.jp', 1889)
GO
INSERT [dbo].[Developer] ([DeveloperID], [DeveloperName], [DeveloperLocation], [DeveloperEmail], [FoundedYear]) VALUES (2, N'Rockstar Games', N'New York City, USA', N'info@rockstargames.com', 1998)
GO
INSERT [dbo].[Developer] ([DeveloperID], [DeveloperName], [DeveloperLocation], [DeveloperEmail], [FoundedYear]) VALUES (3, N'CD Projekt Red', N'Warsaw, Poland', N'contact@cdprojektred.com', 2002)
GO
INSERT [dbo].[Developer] ([DeveloperID], [DeveloperName], [DeveloperLocation], [DeveloperEmail], [FoundedYear]) VALUES (4, N'FromSoftware', N'Tokyo, Japan', N'info@fromsoftware.jp', 1986)
GO
INSERT [dbo].[Developer] ([DeveloperID], [DeveloperName], [DeveloperLocation], [DeveloperEmail], [FoundedYear]) VALUES (5, N'Ubisoft', N'Montreuil, France', N'support@ubisoft.com', 1986)
GO
INSERT [dbo].[Developer] ([DeveloperID], [DeveloperName], [DeveloperLocation], [DeveloperEmail], [FoundedYear]) VALUES (6, N'Valve Corporation', N'Bellevue, USA', N'support@valvesoftware.com', 1996)
GO
INSERT [dbo].[Developer] ([DeveloperID], [DeveloperName], [DeveloperLocation], [DeveloperEmail], [FoundedYear]) VALUES (7, N'Bethesda Game Studios', N'Rockville, USA', N'contact@bethsoft.com', 2001)
GO
INSERT [dbo].[Developer] ([DeveloperID], [DeveloperName], [DeveloperLocation], [DeveloperEmail], [FoundedYear]) VALUES (8, N'Square Enix', N'Tokyo, Japan', N'info@square-enix.com', 1986)
GO
INSERT [dbo].[Developer] ([DeveloperID], [DeveloperName], [DeveloperLocation], [DeveloperEmail], [FoundedYear]) VALUES (9, N'Bandai Namco Entertainment', N'Tokyo, Japan', N'support@bandainamco.co.jp', 2006)
GO
INSERT [dbo].[Developer] ([DeveloperID], [DeveloperName], [DeveloperLocation], [DeveloperEmail], [FoundedYear]) VALUES (10, N'Capcom', N'Osaka, Japan', N'info@capcom.co.jp', 1979)
GO
SET IDENTITY_INSERT [dbo].[Developer] OFF
GO
SET IDENTITY_INSERT [dbo].[Game] ON 
GO
INSERT [dbo].[Game] ([GameID], [GameTitle], [GameSummary], [GameCoverImage], [DateAdded], [DeveloperID], [PublisherID]) VALUES (4, N'GTA 6 ', N'next gta', N'default.jpg', CAST(N'2025-04-07T15:38:19.713' AS DateTime), 2, 2)
GO
INSERT [dbo].[Game] ([GameID], [GameTitle], [GameSummary], [GameCoverImage], [DateAdded], [DeveloperID], [PublisherID]) VALUES (5, N'GTA 6 ', N'next gta', N'default.jpg', CAST(N'2025-04-07T15:38:19.713' AS DateTime), 2, 2)
GO
SET IDENTITY_INSERT [dbo].[Game] OFF
GO
INSERT [dbo].[GameGenre] ([GameID], [GenreID]) VALUES (5, 1)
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
SET IDENTITY_INSERT [dbo].[SystemUser] ON 
GO
INSERT [dbo].[SystemUser] ([SystemUserID], [SystemUserUserName], [SystemUserFirstName], [SystemUserLastName], [SystemUserProfileImage], [SystemUserEmail], [SystemUserPassword], [LastLoginTime]) VALUES (6, N'vaydnn                                            ', N'Hamza', N'Quadri', N'default.png', N'hamza.quadri15@hotmail.com', N'$2a$11$9BNEpbKtjNuyoJa1C5q/2.PXDvQLkDCdNrqx1DHrFOFl4a3XKPXa6', CAST(N'2025-04-07T15:34:44.777' AS DateTime))
GO
INSERT [dbo].[SystemUser] ([SystemUserID], [SystemUserUserName], [SystemUserFirstName], [SystemUserLastName], [SystemUserProfileImage], [SystemUserEmail], [SystemUserPassword], [LastLoginTime]) VALUES (1005, N'JohnDoe23                                         ', N'John', N'Doe', N'default.png', N'john.doe@gmail.com', N'$2a$11$XvCekaDO7Tl.GkJldl1Xv.uGBoXU/1l5114Ww3BbMrkRUCt7deYke', CAST(N'2025-04-06T12:19:22.697' AS DateTime))
GO
INSERT [dbo].[SystemUser] ([SystemUserID], [SystemUserUserName], [SystemUserFirstName], [SystemUserLastName], [SystemUserProfileImage], [SystemUserEmail], [SystemUserPassword], [LastLoginTime]) VALUES (2005, N'JohnDoe                                           ', N'John', N'Doe', N'default.png', N'johndoe@gmail.com', N'$2a$11$lyR341cBRC/EFprwgniZxOjUctttyhas6UNfhThl4yjGxy8Jj7eRi', CAST(N'2025-04-07T15:37:45.183' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[SystemUser] OFF
GO
