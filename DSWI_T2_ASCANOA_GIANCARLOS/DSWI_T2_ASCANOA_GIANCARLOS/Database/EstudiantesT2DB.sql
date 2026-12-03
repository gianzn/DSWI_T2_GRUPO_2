
CREATE DATABASE EstudiantesT2DB;
GO

USE EstudiantesT2DB;
GO

CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Courses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Credit INT NOT NULL,
    Description NVARCHAR(255)
);

CREATE TABLE StudentCourses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL,
    CourseId INT NOT NULL,
    FOREIGN KEY (StudentId)
        REFERENCES Students(Id) ON DELETE CASCADE,
    FOREIGN KEY (CourseId)
        REFERENCES Courses(Id) ON DELETE CASCADE
);

INSERT INTO Courses (Name, Credit, Description)
VALUES
('Matemáticas', 5, 'Curso básico de matemáticas'),
('Programación', 4, 'Introducción a la programación en C#'),
('Historia', 3, 'Historia mundial moderna');

SELECT * FROM Courses;
GO
