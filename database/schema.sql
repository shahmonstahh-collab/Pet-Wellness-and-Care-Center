-- Run in a new PetCare database. Additional tables will be added with their forms.
CREATE TABLE dbo.Users
(
    UserId int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    FullName nvarchar(100) NOT NULL,
    Username nvarchar(50) NOT NULL UNIQUE,
    PasswordHash char(64) NOT NULL,
    Phone nvarchar(30) NOT NULL,
    Role nvarchar(20) NOT NULL CHECK (Role IN ('Admin', 'Vet', 'Receptionist', 'Owner')),
    IsActive bit NOT NULL DEFAULT 1
);
