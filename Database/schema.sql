CREATE DATABASE BasicDataManagementDb;
GO

USE BasicDataManagementDb;
GO

CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    Course NVARCHAR(100) NOT NULL,
    EnrollmentDate DATE NOT NULL
);
GO
