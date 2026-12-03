CREATE DATABASE UNIDB;
GO

USE UNIDB;
GO

-- TABLA STUDENTS
CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- TABLA COURSES
CREATE TABLE Courses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Credit INT NOT NULL,
    Description NVARCHAR(255) NULL
);
GO

-- TABLA STUDENTCOURSES
CREATE TABLE StudentCourses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL,
    CourseId INT NOT NULL,

    CONSTRAINT FK_StudentCourses_Students
        FOREIGN KEY (StudentId)
        REFERENCES Students(Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_StudentCourses_Courses
        FOREIGN KEY (CourseId)
        REFERENCES Courses(Id)
        ON DELETE CASCADE
);
GO

-- CURSOS INICIALES
INSERT INTO Courses (Name, Credit, Description)
VALUES
('Matemáticas', 5, 'Curso básico de matemáticas'),
('Programación', 4, 'Introducción a la programación en C#'),
('Historia', 3, 'Historia mundial moderna');
GO

-- VERIFICAR DATOS
SELECT * FROM Students;
SELECT * FROM Courses;
SELECT * FROM StudentCourses;
GO