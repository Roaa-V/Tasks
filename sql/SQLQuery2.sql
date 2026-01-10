CREATE DATABASE SchoolManagementDB;
GO

USE SchoolManagementDB;
GO
CREATE TABLE Students (
    StudentID INT PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    DateOfBirth DATE,
    Address NVARCHAR(200)
);

CREATE TABLE family_info (
    FamilyID INT PRIMARY KEY,
    StudentID INT,
    FatherName NVARCHAR(100),
    FatherPhone NVARCHAR(20),
    CONSTRAINT FK_Family_Student
        FOREIGN KEY (StudentID)
        REFERENCES Students(StudentID)
);

CREATE TABLE Courses (
    CourseID INT PRIMARY KEY,
    CourseName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(200),
    Resource NVARCHAR(100)
);

CREATE TABLE Classes (
    class_id INT PRIMARY KEY,
    class_code VARCHAR(20),
    room_number VARCHAR(10),
    schedule VARCHAR(50),
    course_id INT,
    FOREIGN KEY (course_id) REFERENCES Courses(CourseID)
);

CREATE TABLE Assignments (
    AssignmentID INT PRIMARY KEY,
    AssignmentName NVARCHAR(100),
    Description NVARCHAR(200),
    DueDate DATE,
    Status NVARCHAR(10) CHECK (Status IN ('Pass', 'Failed')),
    StudentID INT,
    CourseID INT,
    CONSTRAINT FK_Assignment_Student
        FOREIGN KEY (StudentID)
        REFERENCES Students(StudentID),
    CONSTRAINT FK_Assignment_Course
        FOREIGN KEY (CourseID)
        REFERENCES Courses(CourseID)
);

INSERT INTO Students VALUES
(1, 'Roaa Tayseer', '2002-11-23', 'Aqaba'),
(2, 'Sara Khaled', '2003-09-20', 'Amman');

INSERT INTO family_info VALUES
(1, 1, 'Tayseer', '0791234567'),
(2, 2, 'Khaled', '0789876543');

INSERT INTO Courses VALUES
(101, 'Database Systems', 'Introduction to SQL', 'Book'),
(102, 'Programming', 'Basics of Programming', 'Online');

INSERT INTO Classes VALUES
(1, 'DB101', 'A1', 'Sun & Tue 10:00'),
(2, 'PR102', 'B2', 'Mon & Wed 12:00');


INSERT INTO Assignments VALUES
(1, 'SQL Assignment', 'Basic SQL Queries', '2025-01-20', 'Pass', 1, 101),
(2, 'Programming Task', 'Loops and Conditions', '2025-01-25', 'Failed', 2, 102);

SELECT s.FullName, f.FatherName, f.FatherPhone
FROM Students s
INNER JOIN family_info f
ON s.StudentID = f.StudentID;

SELECT s.FullName, a.AssignmentName, a.Status
FROM Students s
LEFT JOIN Assignments a
ON s.StudentID = a.StudentID;

SELECT s.FullName, a.AssignmentName, a.Status
FROM Students s
LEFT JOIN Assignments a
ON s.StudentID = a.StudentID;


UPDATE Assignments
SET Status = 'Pass'
WHERE AssignmentID = 2;
 

 DELETE FROM Assignments
WHERE AssignmentID = 1;
