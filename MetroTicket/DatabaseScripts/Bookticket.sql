create table dbo.Booktickets(
	id int primary key identity(1,1),
	ticketCode varchar(20) not null unique,
	originStationId int not null,
	destinationStationId int not null,
	fareAmount int not null,
	paymentMethod int not null,
	creationTime datetime not null default getdate(),
	modificationTime datetime not null default getdate(),

	CONSTRAINT FK_Booktickets_OriginStation
        FOREIGN KEY (originStationId) REFERENCES dbo.Stations(id),

    CONSTRAINT FK_Booktickets_DestinationStation
        FOREIGN KEY (destinationStationId) REFERENCES dbo.Stations(id)
);

-- CREATE TABLE dbo.Booktickets (id INT PRIMARY KEY IDENTITY(1,1), ticketCode VARCHAR(20) NOT NULL UNIQUE, originStationId INT NOT NULL, destinationStationId INT NOT NULL, fareAmount INT NOT NULL, paymentMethod INT NOT NULL, creationTime DATETIME NOT NULL DEFAULT GETDATE(), modificationTime DATETIME NOT NULL DEFAULT GETDATE(), CONSTRAINT FK_Booktickets_OriginStation FOREIGN KEY (originStationId) REFERENCES dbo.Stations(id), CONSTRAINT FK_Booktickets_DestinationStation FOREIGN KEY (destinationStationId) REFERENCES dbo.Stations(id));