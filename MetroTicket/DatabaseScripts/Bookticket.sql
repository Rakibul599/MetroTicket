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