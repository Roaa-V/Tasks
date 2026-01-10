CREATE DATABASE CourseRegistrationDB;
GO

USE CourseRegistrationDB;
GO


CREATE TABLE Departments (
    Department_ID INT PRIMARY KEY,
    Department_Name NVARCHAR(100) NOT NULL
);


CREATE TABLE Departments (
    Department_ID INT PRIMARY KEY,
    Department_Name NVARCHAR(100) NOT NULL
);

INSERT INTO Departments VALUES
(1, 'Computer Science'),
(2, 'Engineering'),
(3, 'Mathematics'),
(4, 'Business'),
(5, 'Information Systems');
  
  CREATE TABLE Instructors (
    Instructor_ID INT PRIMARY KEY,
    Name NVARCHAR(100),
    Department_ID INT,
    Email NVARCHAR(100),
    FOREIGN KEY (Department_ID) REFERENCES Departments(Department_ID)
);


INSERT INTO Instructors VALUES
(1, 'Dr. Ahmad', 1, 'ahmad@uni.edu'),
(2, 'Dr. Lina', 2, 'lina@uni.edu'),
(3, 'Dr. Samer', 3, 'samer@uni.edu'),
(4, 'Dr. Rana', 4, 'rana@uni.edu'),
(5, 'Dr. Omar', 5, 'omar@uni.edu');

CREATE TABLE Courses (
    Course_ID INT PRIMARY KEY,
    Course_Name NVARCHAR(100),
    Instructor_ID INT,
    Credits INT,
    Department_ID INT,
    FOREIGN KEY (Instructor_ID) REFERENCES Instructors(Instructor_ID),
    FOREIGN KEY (Department_ID) REFERENCES Departments(Department_ID)
);


INSERT INTO Courses VALUES
(101, 'Database Systems', 1, 3, 1),
(102, 'Software Engineering', 2, 3, 2),
(103, 'Calculus II', 3, 4, 3),
(104, 'Marketing Basics', 4, 3, 4),
(105, 'Web Development', 5, 3, 5);



CREATE TABLE Students (
    Student_ID INT PRIMARY KEY,
    First_Name NVARCHAR(50),
    Last_Name NVARCHAR(50),
    Email NVARCHAR(100),
    Phone_Number NVARCHAR(20),
    Enrollment_Date DATE
);


INSERT INTO Students VALUES
(1, 'Ali', 'Hassan', 'ali@uni.edu', '0791111111', '2023-09-01'),
(2, 'Sara', 'Khaled', 'sara@uni.edu', '0792222222', '2023-09-01'),
(3, 'Omar', 'Nasser', 'omar@uni.edu', '0793333333', '2023-09-01'),
(4, 'Lina', 'Ahmad', 'lina@uni.edu', '0794444444', '2023-09-01'),
(5, 'Noor', 'Yousef', 'noor@uni.edu', '0795555555', '2023-09-01');


CREATE TABLE Enrollments (
    Enrollment_ID INT PRIMARY KEY,
    Student_ID INT,
    Course_ID INT,
    Enrollment_Date DATE,
    Status NVARCHAR(20)
        CHECK (Status IN ('Enrolled', 'Completed', 'Withdrawn')),
    FOREIGN KEY (Student_ID) REFERENCES Students(Student_ID),
    FOREIGN KEY (Course_ID) REFERENCES Courses(Course_ID)
);


INSERT INTO Enrollments VALUES
(1, 1, 101, '2024-01-10', 'Completed'),
(2, 2, 101, '2024-01-10', 'Enrolled'),
(3, 3, 102, '2024-01-12', 'Completed'),
(4, 4, 103, '2024-01-15', 'Withdrawn'),
(5, 5, 105, '2024-01-20', 'Enrolled');

CREATE TABLE Course_Requirements (
    Course_ID INT,
    Prerequisite_Course_ID INT,
    PRIMARY KEY (Course_ID, Prerequisite_Course_ID),
    FOREIGN KEY (Course_ID) REFERENCES Courses(Course_ID),
    FOREIGN KEY (Prerequisite_Course_ID) REFERENCES Courses(Course_ID)
);


INSERT INTO Course_Requirements VALUES
(102, 101),
(105, 101);


SELECT s.First_Name, s.Last_Name
FROM Students s
JOIN Enrollments e ON s.Student_ID = e.Student_ID
WHERE e.Course_ID = 101;


INSERT INTO Students
VALUES (6, 'Huda', 'Salem', 'huda@uni.edu', '0796666666', '2024-02-01');


UPDATE Enrollments
SET Status = 'Completed'
WHERE Enrollment_ID = 2;


SELECT Course_Name
FROM Courses
WHERE Instructor_ID = 1;


SELECT s.First_Name, s.Last_Name
FROM Students s
JOIN Enrollments e ON s.Student_ID = e.Student_ID
WHERE e.Course_ID = 101 AND e.Status = 'Completed';


SELECT Course_Name
FROM Courses
WHERE Department_ID = 1;


INSERT INTO Enrollments
VALUES (6, 6, 105, GETDATE(), 'Enrolled');


SELECT s.First_Name, s.Last_Name
FROM Students s
JOIN Enrollments e ON s.Student_ID = e.Student_ID
JOIN Course_Requirements cr ON e.Course_ID = cr.Course_ID
WHERE s.Student_ID NOT IN (
    SELECT Student_ID
    FROM Enrollments
    WHERE Course_ID = cr.Prerequisite_Course_ID
    AND Status = 'Completed'
);



