USE master;
GO

IF DB_ID('SecureSoccerTournamentDB') IS NULL
BEGIN
    CREATE DATABASE SecureSoccerTournamentDB;
END
GO

USE SecureSoccerTournamentDB;
GO

IF OBJECT_ID('Roles', 'U') IS NULL
BEGIN
    CREATE TABLE Roles (
        RoleId INT PRIMARY KEY IDENTITY(1,1),
        RoleName NVARCHAR(50) NOT NULL UNIQUE
    );
END
GO

IF OBJECT_ID('Users', 'U') IS NULL
BEGIN
    CREATE TABLE Users (
        UserId INT PRIMARY KEY IDENTITY(1,1),
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(255) NOT NULL,
        RoleId INT NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
    );
END
GO

IF OBJECT_ID('Tournaments', 'U') IS NULL
BEGIN
    CREATE TABLE Tournaments (
        TournamentId INT PRIMARY KEY IDENTITY(1,1),
        TournamentName NVARCHAR(100) NOT NULL,
        Location NVARCHAR(100) NOT NULL,
        TournamentDate DATE NOT NULL,
        Description NVARCHAR(500) NULL,
        CreatedByAdminId INT NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (CreatedByAdminId) REFERENCES Users(UserId)
    );
END
GO

IF OBJECT_ID('Teams', 'U') IS NULL
BEGIN
    CREATE TABLE Teams (
        TeamId INT PRIMARY KEY IDENTITY(1,1),
        TeamName NVARCHAR(100) NOT NULL,
        CoachName NVARCHAR(100) NOT NULL,
        ManagerUserId INT NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (ManagerUserId) REFERENCES Users(UserId)
    );
END
GO

IF OBJECT_ID('Registrations', 'U') IS NULL
BEGIN
    CREATE TABLE Registrations (
        RegistrationId INT PRIMARY KEY IDENTITY(1,1),
        TeamId INT NOT NULL,
        TournamentId INT NOT NULL,
        DocumentFileName NVARCHAR(255) NOT NULL,
        DocumentPath NVARCHAR(255) NOT NULL,
        Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
        SubmittedAt DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (TeamId) REFERENCES Teams(TeamId),
        FOREIGN KEY (TournamentId) REFERENCES Tournaments(TournamentId)
    );
END
GO

IF OBJECT_ID('AuditLogs', 'U') IS NULL
BEGIN
    CREATE TABLE AuditLogs (
        LogId INT PRIMARY KEY IDENTITY(1,1),
        UserId INT NULL,
        Action NVARCHAR(255) NOT NULL,
        Details NVARCHAR(1000) NULL,
        IPAddress NVARCHAR(50) NULL,
        Timestamp DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (UserId) REFERENCES Users(UserId)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'Admin')
    INSERT INTO Roles (RoleName) VALUES ('Admin');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'User')
    INSERT INTO Roles (RoleName) VALUES ('User');
GO

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@soccer.com')
BEGIN
    INSERT INTO Users (FullName, Email, PasswordHash, RoleId, CreatedAt)
    VALUES (
        'System Admin',
        'admin@soccer.com',
        '$2a$11$wQnP0K8m2Yx4S2Q3V4h5eO0uU3M0cG1R6P0uC3uQ6nY7xW1fT8o9K',
        1,
        GETDATE()
    );
END
GO

select * from Users;