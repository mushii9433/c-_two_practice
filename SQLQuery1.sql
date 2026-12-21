CREATE DATABASE StudentDB;
GO

USE StudentDB;
GO

CREATE TABLE Students
(
    StudentID INT PRIMARY KEY,
    StudentName VARCHAR(100),
    Department VARCHAR(100),
    Age INT
);

INSERT INTO Students
VALUES
(1, 'Ahmed', 'IT', 22),
(2, 'Amina', 'Business', 21),
(3, 'Mohamed', 'Computer Science', 23);