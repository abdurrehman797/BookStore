CREATE TABLE Users (
    UserId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Username NVARCHAR(20) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role NVARCHAR(10) NOT NULL DEFAULT 'Customer'
);
CREATE TABLE Books (
    BookId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Title NVARCHAR(150) NOT NULL,
    Author NVARCHAR(100) NOT NULL,
    Price DECIMAL(8,2) NOT NULL CHECK (Price > 0)
);
INSERT INTO Books (Title, Author, Price) VALUES
('The Great Gatsby','F. Scott Fitzgerald',12.99),
('To Kill a Mockingbird','Harper Lee',14.50),
('1984','George Orwell',10.99);
