-- DROP SCHEMA dbo;

DROP DATABASE IF EXISTS ParqueTematicoVirtual;

CREATE DATABASE ParqueTematicoVirtual;

-- CREATE SCHEMA dbo;
-- ParqueTematicoVirtual.dbo.AppSettings definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.AppSettings;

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

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Attractions;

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

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Events;

CREATE TABLE ParqueTematicoVirtual.dbo.Events (
	EventId uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[Date] datetimeoffset NOT NULL,
	[Time] time NOT NULL,
	Capacity int NOT NULL,
	AdditionalCost int NOT NULL,
	CONSTRAINT PK_Events PRIMARY KEY (EventId)
);


-- ParqueTematicoVirtual.dbo.Roles definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Roles;

CREATE TABLE ParqueTematicoVirtual.dbo.Roles (
	RoleId uniqueidentifier NOT NULL,
	Name nvarchar(450) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK_Roles PRIMARY KEY (RoleId)
);
 CREATE UNIQUE NONCLUSTERED INDEX IX_Roles_Name ON ParqueTematicoVirtual.dbo.Roles (  Name ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.Users definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Users;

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

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.[__EFMigrationsHistory];

CREATE TABLE ParqueTematicoVirtual.dbo.[__EFMigrationsHistory] (
	MigrationId nvarchar(150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	ProductVersion nvarchar(32) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY (MigrationId)
);


-- ParqueTematicoVirtual.dbo.EventAttraction definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.EventAttraction;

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

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Incidents;

CREATE TABLE ParqueTematicoVirtual.dbo.Incidents (
	IncidentId uniqueidentifier NOT NULL,
	Reason nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	IsActive bit NOT NULL,
	AttractionId uniqueidentifier NULL,
	CONSTRAINT PK_Incidents PRIMARY KEY (IncidentId),
	CONSTRAINT FK_Incidents_Attractions_AttractionId FOREIGN KEY (AttractionId) REFERENCES ParqueTematicoVirtual.dbo.Attractions(AttractionId)
);
 CREATE NONCLUSTERED INDEX IX_Incidents_AttractionId ON ParqueTematicoVirtual.dbo.Incidents (  AttractionId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.Scores definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Scores;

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

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Tickets;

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

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.UserRole;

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

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Visits;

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