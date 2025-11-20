-- DROP SCHEMA dbo;

DROP DATABASE IF EXISTS ParqueTematicoVirtual;

CREATE DATABASE ParqueTematicoVirtual;

-- CREATE SCHEMA dbo;
-- ParqueTematicoVirtual.dbo.AppSettings definition

CREATE TABLE ParqueTematicoVirtual.dbo.AppSettings (
	AppSettingId uniqueidentifier NOT NULL,
	[Key] nvarchar(450) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Value nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	CONSTRAINT PK_AppSettings PRIMARY KEY (AppSettingId)
);
 CREATE UNIQUE NONCLUSTERED INDEX IX_AppSettings_Key ON ParqueTematicoVirtual.dbo.AppSettings (  [Key] ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.Attractions definition


CREATE TABLE ParqueTematicoVirtual.dbo.Attractions (
	AttractionId uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Capacity int NOT NULL,
	MinimumAge int NOT NULL,
	Description nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[Type] int NOT NULL,
	IsActive bit NOT NULL,
	CONSTRAINT PK_Attractions PRIMARY KEY (AttractionId)
);


-- ParqueTematicoVirtual.dbo.Events definition


CREATE TABLE ParqueTematicoVirtual.dbo.Events (
	EventId uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[Date] datetimeoffset NOT NULL,
	[Time] time NOT NULL,
	Capacity int NOT NULL,
	AdditionalCost int NOT NULL,
	CONSTRAINT PK_Events PRIMARY KEY (EventId)
);


-- ParqueTematicoVirtual.dbo.Rewards definition
CREATE TABLE ParqueTematicoVirtual.dbo.Rewards (
	RewardId uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Description nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Cost int NOT NULL,
	Quantity int NOT NULL,
	MembershipLevelRequired int NULL,
	CONSTRAINT PK_Rewards PRIMARY KEY (RewardId)
);


-- ParqueTematicoVirtual.dbo.Roles definition


CREATE TABLE ParqueTematicoVirtual.dbo.Roles (
	RoleId uniqueidentifier NOT NULL,
	Name nvarchar(450) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK_Roles PRIMARY KEY (RoleId)
);
 CREATE UNIQUE NONCLUSTERED INDEX IX_Roles_Name ON ParqueTematicoVirtual.dbo.Roles (  Name ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.Users definition


CREATE TABLE ParqueTematicoVirtual.dbo.Users (
	UserId uniqueidentifier NOT NULL,
	FirstName nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	LastName nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Email nvarchar(450) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	PasswordHash varbinary(MAX) NOT NULL,
	PasswordSalt varbinary(MAX) NOT NULL,
	MembershipLevel int NULL,
	BirthDate datetimeoffset NULL,
	CONSTRAINT PK_Users PRIMARY KEY (UserId)
);
 CREATE UNIQUE NONCLUSTERED INDEX IX_Users_Email ON ParqueTematicoVirtual.dbo.Users (  Email ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.[__EFMigrationsHistory] definition

CREATE TABLE ParqueTematicoVirtual.dbo.[__EFMigrationsHistory] (
	MigrationId nvarchar(150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	ProductVersion nvarchar(32) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY (MigrationId)
);


-- ParqueTematicoVirtual.dbo.EventAttraction definition


CREATE TABLE ParqueTematicoVirtual.dbo.EventAttraction (
	EventId uniqueidentifier NOT NULL,
	AttractionId uniqueidentifier NOT NULL,
	CONSTRAINT PK_EventAttraction PRIMARY KEY (EventId,AttractionId),
	CONSTRAINT FK_EventAttraction_Attractions_AttractionId FOREIGN KEY (AttractionId) REFERENCES ParqueTematicoVirtual.dbo.Attractions(AttractionId) ON DELETE CASCADE,
	CONSTRAINT FK_EventAttraction_Events_EventId FOREIGN KEY (EventId) REFERENCES ParqueTematicoVirtual.dbo.Events(EventId) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_EventAttraction_AttractionId ON ParqueTematicoVirtual.dbo.EventAttraction (  AttractionId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.Incidents definition

CREATE TABLE ParqueTematicoVirtual.dbo.Incidents (
	IncidentId uniqueidentifier NOT NULL,
	Reason nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	IsActive bit NOT NULL,
	AttractionId uniqueidentifier NULL,
	ActiveFrom datetimeoffset NULL,
	ActiveUntil datetimeoffset NULL,
	CONSTRAINT PK_Incidents PRIMARY KEY (IncidentId),
	CONSTRAINT FK_Incidents_Attractions_AttractionId FOREIGN KEY (AttractionId) REFERENCES ParqueTematicoVirtual.dbo.Attractions(AttractionId) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Incidents_AttractionId ON ParqueTematicoVirtual.dbo.Incidents (  AttractionId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.Maintenances definition

CREATE TABLE ParqueTematicoVirtual.dbo.Maintenances (
	Id uniqueidentifier NOT NULL,
	AttractionId uniqueidentifier NULL,
	Description nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	ScheduledStart datetimeoffset NOT NULL,
	EstimatedDuration time NOT NULL,
	IncidentId uniqueidentifier NULL,
	CONSTRAINT PK_Maintenances PRIMARY KEY (Id),
	CONSTRAINT FK_Maintenances_Attractions_AttractionId FOREIGN KEY (AttractionId) REFERENCES ParqueTematicoVirtual.dbo.Attractions(AttractionId) ON DELETE CASCADE,
	CONSTRAINT FK_Maintenances_Incidents_IncidentId FOREIGN KEY (IncidentId) REFERENCES ParqueTematicoVirtual.dbo.Incidents(IncidentId)
);
 CREATE NONCLUSTERED INDEX IX_Maintenances_AttractionId ON ParqueTematicoVirtual.dbo.Maintenances (  AttractionId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Maintenances_IncidentId ON ParqueTematicoVirtual.dbo.Maintenances (  IncidentId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.PointTransactions definition

CREATE TABLE ParqueTematicoVirtual.dbo.PointTransactions (
	PointTransactionId uniqueidentifier NOT NULL,
	UserId uniqueidentifier NOT NULL,
	Points int NOT NULL,
	[Timestamp] datetimeoffset NOT NULL,
	Reason nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	RankingStrategyName nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK_PointTransactions PRIMARY KEY (PointTransactionId),
	CONSTRAINT FK_PointTransactions_Users_UserId FOREIGN KEY (UserId) REFERENCES ParqueTematicoVirtual.dbo.Users(UserId) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_PointTransactions_UserId ON ParqueTematicoVirtual.dbo.PointTransactions (  UserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.Scores definition

CREATE TABLE ParqueTematicoVirtual.dbo.Scores (
	ScoreId uniqueidentifier NOT NULL,
	UserId uniqueidentifier NOT NULL,
	LastUpdated datetimeoffset NOT NULL,
	[Date] date NOT NULL,
	AccumulatedPoints int NOT NULL,
	CONSTRAINT PK_Scores PRIMARY KEY (ScoreId),
	CONSTRAINT FK_Scores_Users_UserId FOREIGN KEY (UserId) REFERENCES ParqueTematicoVirtual.dbo.Users(UserId) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Scores_UserId ON ParqueTematicoVirtual.dbo.Scores (  UserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.Tickets definition

CREATE TABLE ParqueTematicoVirtual.dbo.Tickets (
	TicketId uniqueidentifier NOT NULL,
	OwnerId uniqueidentifier NOT NULL,
	VisitDate datetimeoffset NOT NULL,
	[Type] int NOT NULL,
	TicketType nvarchar(13) COLLATE SQL_Latin1_General_CP1_CI_AS DEFAULT N'' NOT NULL,
	EventId uniqueidentifier NULL,
	CONSTRAINT PK_Tickets PRIMARY KEY (TicketId),
	CONSTRAINT FK_Tickets_Events_EventId FOREIGN KEY (EventId) REFERENCES ParqueTematicoVirtual.dbo.Events(EventId) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Tickets_EventId ON ParqueTematicoVirtual.dbo.Tickets (  EventId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.UserRole definition

CREATE TABLE ParqueTematicoVirtual.dbo.UserRole (
	UserId uniqueidentifier NOT NULL,
	RoleId uniqueidentifier NOT NULL,
	CONSTRAINT PK_UserRole PRIMARY KEY (UserId,RoleId),
	CONSTRAINT FK_UserRole_Roles_RoleId FOREIGN KEY (RoleId) REFERENCES ParqueTematicoVirtual.dbo.Roles(RoleId) ON DELETE CASCADE,
	CONSTRAINT FK_UserRole_Users_UserId FOREIGN KEY (UserId) REFERENCES ParqueTematicoVirtual.dbo.Users(UserId) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_UserRole_RoleId ON ParqueTematicoVirtual.dbo.UserRole (  RoleId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.Visits definition

CREATE TABLE ParqueTematicoVirtual.dbo.Visits (
	VisitId uniqueidentifier NOT NULL,
	EntryTime datetimeoffset NOT NULL,
	ExitTime datetimeoffset NULL,
	AttractionId uniqueidentifier NOT NULL,
	TicketId uniqueidentifier NOT NULL,
	UserId uniqueidentifier NOT NULL,
	AccountedForPoints bit DEFAULT CONVERT([bit],(0)) NOT NULL,
	CONSTRAINT PK_Visits PRIMARY KEY (VisitId),
	CONSTRAINT FK_Visits_Attractions_AttractionId FOREIGN KEY (AttractionId) REFERENCES ParqueTematicoVirtual.dbo.Attractions(AttractionId) ON DELETE CASCADE,
	CONSTRAINT FK_Visits_Tickets_TicketId FOREIGN KEY (TicketId) REFERENCES ParqueTematicoVirtual.dbo.Tickets(TicketId),
	CONSTRAINT FK_Visits_Users_UserId FOREIGN KEY (UserId) REFERENCES ParqueTematicoVirtual.dbo.Users(UserId) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Visits_AttractionId ON ParqueTematicoVirtual.dbo.Visits (  AttractionId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Visits_TicketId ON ParqueTematicoVirtual.dbo.Visits (  TicketId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Visits_UserId ON ParqueTematicoVirtual.dbo.Visits (  UserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;

INSERT INTO ParqueTematicoVirtual.dbo.AppSettings (AppSettingId,[Key],Value) VALUES
	 (N'26FAA9C8-9E8A-42FE-9185-08DE2873CCF0',N'ActiveRankingStrategy',N'PointsPerAttraction');
INSERT INTO ParqueTematicoVirtual.dbo.Attractions (AttractionId,Name,Capacity,MinimumAge,Description,[Type],IsActive) VALUES
	 (N'03F5F7A0-06D0-4187-2D5A-08DE28736524',N'Simulador 1990',10,0,N'',1,1),
	 (N'F602604F-2620-4918-2D5B-08DE28736524',N'Montaña Rusa',33,14,N'',0,1),
	 (N'B59914D3-3C07-4565-2D5C-08DE28736524',N'Escape Room',5,5,N'',3,1),
	 (N'6D25D724-CF01-4645-2D5D-08DE28736524',N'Family Fest',100,0,N'',2,1);
INSERT INTO ParqueTematicoVirtual.dbo.Events (EventId,Name,[Date],[Time],Capacity,AdditionalCost) VALUES
	 (N'053215DA-6B07-4BD5-5BB9-08DE28739A3A',N'Fin de Año','2025-11-20 20:29:51.1980000 +00:00','22:22:00.0000000',100,2000),
	 (N'64BFEBED-73FD-406B-5BBA-08DE28739A3A',N'Navidad','2025-11-20 20:30:32.3450000 +00:00','11:00:00.0000000',10,100);
INSERT INTO ParqueTematicoVirtual.dbo.EventAttraction (EventId,AttractionId) VALUES
	 (N'053215DA-6B07-4BD5-5BB9-08DE28739A3A',N'B59914D3-3C07-4565-2D5C-08DE28736524');
INSERT INTO ParqueTematicoVirtual.dbo.Incidents (IncidentId,Reason,IsActive,AttractionId,ActiveFrom,ActiveUntil) VALUES
	 (N'854E0AF5-B7CE-4A04-F6C4-08DE28737E16',N'No anda la pantalla',1,N'03F5F7A0-06D0-4187-2D5A-08DE28736524',NULL,NULL),
	 (N'22AD02E0-F32B-4036-F6C5-08DE28737E16',N'Mantenimiento preventivo: Chequeo de rieles',1,N'F602604F-2620-4918-2D5B-08DE28736524','2025-11-21 11:11:00.0000000 -03:00','2025-11-21 22:22:00.0000000 -03:00');
INSERT INTO ParqueTematicoVirtual.dbo.Maintenances (Id,AttractionId,Description,ScheduledStart,EstimatedDuration,IncidentId) VALUES
	 (N'BF610C50-0408-46F6-F129-08DE28738B29',N'F602604F-2620-4918-2D5B-08DE28736524',N'Chequeo de rieles','2025-11-21 11:11:00.0000000 -03:00','11:11:00.0000000',N'22AD02E0-F32B-4036-F6C5-08DE28737E16');
INSERT INTO ParqueTematicoVirtual.dbo.Users (UserId,FirstName,LastName,Email,PasswordHash,PasswordSalt,MembershipLevel,BirthDate) VALUES
	 (N'645559A6-3059-41DA-28E0-08DE28734754',N'Admin',N'Admin',N'admin@mail.com',0xC0437C1F79B44F65B9C13DFBC3AF9350319ABA94AAD57386E073966455A73D21,0x9C546381C4EBA386DD9C9DB1A928A7C7,0,'2025-11-20 20:27:28.8260000 +00:00'),
	 (N'19B5D097-BAB1-4378-28E1-08DE28734754',N'Juan',N'Perez',N'j@mail.com',0x9F6CBBED51FFDB1DD4D48D1872A4EC62E70A611DECA6349A03B577C73959A9F7,0x7124DAC6E70C63C25BDA30A59BA09694,0,'2025-11-20 20:38:26.5450000 +00:00'),
	 (N'E80DB98D-8C38-49CD-28E2-08DE28734754',N'Operador',N'Operador',N'operador@mail.com',0x340373BF56EF691FF9954ABADB7E6304D21CB08966631C09002BC9A1AB0BEB16,0xAE0BF1D8801926ED0087FA5408A6C2C2,2,'2025-11-10 03:00:00.0000000 +00:00');
INSERT INTO ParqueTematicoVirtual.dbo.PointTransactions (PointTransactionId,UserId,Points,[Timestamp],Reason,RankingStrategyName) VALUES
	 (N'52EAF73B-201B-4394-3B97-08DE28747630',N'645559A6-3059-41DA-28E0-08DE28734754',5,'2025-11-20 17:36:19.7307500 -03:00',N'Visited Family Fest (Show)',N'PointsPerAttraction'),
	 (N'522FCABC-71DB-40B3-3B98-08DE28747630',N'645559A6-3059-41DA-28E0-08DE28734754',5,'2025-11-20 17:36:19.7307500 -03:00',N'Visited Family Fest (Show)',N'PointsPerAttraction'),
	 (N'0B9AA084-7A07-4A7D-3B99-08DE28747630',N'645559A6-3059-41DA-28E0-08DE28734754',5,'2025-11-20 17:36:19.7307500 -03:00',N'Visited Family Fest (Show)',N'PointsPerAttraction'),
	 (N'5BD280E3-F5B0-4C0E-3B9A-08DE28747630',N'645559A6-3059-41DA-28E0-08DE28734754',-1,'0001-01-01 00:00:00.0000000 +00:00',N'Reward trade: Perfume',N''),
	 (N'19180666-F3A0-4A82-3B9B-08DE28747630',N'19B5D097-BAB1-4378-28E1-08DE28734754',5,'2025-11-20 17:40:50.8090701 -03:00',N'Visited Family Fest (Show)',N'PointsPerAttraction'),
	 (N'B2A4AAB3-4C7C-4388-3B9C-08DE28747630',N'19B5D097-BAB1-4378-28E1-08DE28734754',-1,'0001-01-01 00:00:00.0000000 +00:00',N'Reward trade: Perfume',N'');
INSERT INTO ParqueTematicoVirtual.dbo.Rewards (RewardId,Name,Description,Cost,Quantity,MembershipLevelRequired) VALUES
	 (N'16DC2687-525B-44ED-0F5F-08DE2873BA3F',N'Chicles',N'Sabrosos',10,100,0),
	 (N'BB33E508-4456-4920-0F60-08DE2873BA3F',N'iPhone (apple)',N'El mejor celular',1000,3,1),
	 (N'E25049C3-C602-4E65-0F61-08DE2873BA3F',N'Perfume',N'Rico!',1,0,0);
INSERT INTO ParqueTematicoVirtual.dbo.Roles (RoleId,Name) VALUES
	 (N'9AC7FBAB-3088-4F12-18FC-08DE28734750',N'Administrator'),
	 (N'ACF203BC-AB0C-415F-18FD-08DE28734750',N'Operator'),
	 (N'E8E203E7-BA14-420D-18FB-08DE28734750',N'Visitor');
INSERT INTO ParqueTematicoVirtual.dbo.Scores (ScoreId,UserId,LastUpdated,[Date],AccumulatedPoints) VALUES
	 (N'FBFE3743-174B-44AE-92C4-08DE28747633',N'645559A6-3059-41DA-28E0-08DE28734754','2025-11-20 17:36:19.7307500 -03:00','2025-11-20',15),
	 (N'FC61B92B-EC72-4C16-92C5-08DE28747633',N'19B5D097-BAB1-4378-28E1-08DE28734754','2025-11-20 17:40:50.8090701 -03:00','2025-11-20',5);
INSERT INTO ParqueTematicoVirtual.dbo.Tickets (TicketId,OwnerId,VisitDate,[Type],TicketType,EventId) VALUES
	 (N'DC4DED67-21C9-4C8D-8546-08DE2873476E',N'645559A6-3059-41DA-28E0-08DE28734754','2025-11-20 17:27:51.7950516 -03:00',1,N'Base',NULL),
	 (N'CDD45F5F-F314-4497-8547-08DE2873476E',N'645559A6-3059-41DA-28E0-08DE28734754','2025-11-20 20:31:41.6190000 +00:00',0,N'Base',NULL),
	 (N'F8BFB2EC-D989-420C-8548-08DE2873476E',N'19B5D097-BAB1-4378-28E1-08DE28734754','2025-11-20 17:38:38.9042845 -03:00',1,N'Base',NULL),
	 (N'101AD672-CE4B-4D51-8549-08DE2873476E',N'19B5D097-BAB1-4378-28E1-08DE28734754','2025-11-20 20:38:51.0390000 +00:00',0,N'Base',NULL),
	 (N'91557824-9A6B-4E97-854A-08DE2873476E',N'E80DB98D-8C38-49CD-28E2-08DE28734754','2025-11-20 17:41:50.0446775 -03:00',1,N'Base',NULL);
INSERT INTO ParqueTematicoVirtual.dbo.UserRole (UserId,RoleId) VALUES
	 (N'645559A6-3059-41DA-28E0-08DE28734754',N'E8E203E7-BA14-420D-18FB-08DE28734750'),
	 (N'19B5D097-BAB1-4378-28E1-08DE28734754',N'E8E203E7-BA14-420D-18FB-08DE28734750'),
	 (N'645559A6-3059-41DA-28E0-08DE28734754',N'9AC7FBAB-3088-4F12-18FC-08DE28734750'),
	 (N'E80DB98D-8C38-49CD-28E2-08DE28734754',N'ACF203BC-AB0C-415F-18FD-08DE28734750');
INSERT INTO ParqueTematicoVirtual.dbo.Visits (VisitId,EntryTime,ExitTime,AttractionId,TicketId,UserId,AccountedForPoints) VALUES
	 (N'D15EDB05-C7A9-45F6-832B-08DE28743BE3','2025-11-20 17:34:41.9238907 -03:00','2025-11-20 17:35:03.5843552 -03:00',N'6D25D724-CF01-4645-2D5D-08DE28736524',N'CDD45F5F-F314-4497-8547-08DE2873476E',N'645559A6-3059-41DA-28E0-08DE28734754',1),
	 (N'B16C2657-2A6D-4D9C-832C-08DE28743BE3','2025-11-20 17:35:32.5616227 -03:00','2025-11-20 17:35:42.3317471 -03:00',N'6D25D724-CF01-4645-2D5D-08DE28736524',N'CDD45F5F-F314-4497-8547-08DE2873476E',N'645559A6-3059-41DA-28E0-08DE28734754',1),
	 (N'AF3C2BEA-EB34-4D12-832D-08DE28743BE3','2025-11-20 17:35:46.2842834 -03:00','2025-11-20 17:35:50.0693833 -03:00',N'6D25D724-CF01-4645-2D5D-08DE28736524',N'CDD45F5F-F314-4497-8547-08DE2873476E',N'645559A6-3059-41DA-28E0-08DE28734754',1),
	 (N'030F1658-A3AE-4198-832E-08DE28743BE3','2025-11-20 17:40:23.3878309 -03:00','2025-11-20 17:40:27.9559648 -03:00',N'6D25D724-CF01-4645-2D5D-08DE28736524',N'101AD672-CE4B-4D51-8549-08DE2873476E',N'19B5D097-BAB1-4378-28E1-08DE28734754',1);
INSERT INTO ParqueTematicoVirtual.dbo.[__EFMigrationsHistory] (MigrationId,ProductVersion) VALUES
	 (N'20250909181840_InitialCreate',N'9.0.9'),
	 (N'20250911142530_EventUpdate',N'9.0.9'),
	 (N'20250912211645_AttractionConfiguration',N'9.0.9'),
	 (N'20250913165432_UserRolesRefactor',N'9.0.9'),
	 (N'20250915120754_ScoreAndAppSettingCreation',N'9.0.9'),
	 (N'20250916144726_TicketRepositoryCreation',N'9.0.9'),
	 (N'20250918222731_VisitExitTimeIsNowNullable',N'9.0.9'),
	 (N'20250923153723_VisitAccountedForPointsAttribute',N'9.0.9'),
	 (N'20250927140005_TicketOwnerNavigationRemoval',N'9.0.9'),
	 (N'20250930192557_AddEventIdToTickets',N'9.0.9');
INSERT INTO ParqueTematicoVirtual.dbo.[__EFMigrationsHistory] (MigrationId,ProductVersion) VALUES
	 (N'20251001220137_FixAttractionVisitsRelationship',N'9.0.9'),
	 (N'20251001230910_SpecialEventTicketIncludedAttractionsRefactor',N'9.0.9'),
	 (N'20251005162814_EventDateTimeToDateTimeOffset',N'9.0.9'),
	 (N'20251008192245_FixEventAttractionManyToManyRelationship',N'9.0.9'),
	 (N'20251014190000_RewardRepositoryCreation',N'9.0.9'),
	 (N'20251015223313_PointTransactionTableCreation',N'9.0.9'),
	 (N'20251016145755_MaintenanceFeature',N'9.0.9'),
	 (N'20251117222432_Incident-Maintenance-Relationship',N'9.0.9'),
	 (N'20251117224540_IncidentMaintenanceNavigation',N'9.0.9');
