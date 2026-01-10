CREATE DATABASE LibraryDB;

CREATE TABLE Books (
    ID INT PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Author NVARCHAR(100),
    Price DECIMAL(6,2),
    IsAvailable BIT
);
INSERT INTO Books (ID, Title, Author, Price, IsAvailable)
VALUES
(1, 'Clean Code', 'Robert C. Martin', 60, 1),
(2, 'The Pragmatic Programmer', 'Andrew Hunt', 45, 1),
(3, 'Database Systems', 'Elmasri', 80, 0);

SELECT * FROM Books;


SELECT *
FROM Books
WHERE Price > 50;

UPDATE Books
SET Price = 70
WHERE ID = 1;

DELETE FROM Books
WHERE ID = 3;

SELECT * FROM Books;

