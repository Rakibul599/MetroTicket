use MetroRailDb;
go
create table dbo.Stations(
id int primary key identity(1,1),
nameEn nvarchar(150) not null,
nameBn nvarchar(150) not null,
distanceKm decimal(6,2) not null unique,
status bit not null default 1,
version int not null default 1, 
creationTime datetime not null default getdate(),
modificationTime datetime not null default getdate()
);

--alter table Stations drop constraint DF__Stations__status__52593CB8;
--alter table Stations alter column status int not null;

--INSERT INTO dbo.Stations (nameEn, nameBn, distanceKm)
--VALUES 
--    (N'Uttara North', N'উত্তরা উত্তর', 0.00),
--    (N'Agargaon', N'আগারগাঁও', 11.73),
--    (N'Motijheel', N'মতিঝিল', 20.10