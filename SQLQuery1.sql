DROP TABLE IF EXISTS Users;
DROP TABLE IF EXISTS Members;

CREATE TABLE Users
(
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(50) NOT NULL,
    Role VARCHAR(20) NOT NULL
);

INSERT INTO Users (Username, Password, Role)
VALUES
('Mohsin@gmail.com', '123', 'Admin'),
('Hamza@gmail.com', '456', 'Trainer'),
('Ahsan@gmail.com', '789', 'Receptionist');

CREATE TABLE Members
(
    MemberID INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    CNIC VARCHAR(20) NOT NULL,
    Gender VARCHAR(10),
    DOB DATE,
    Phone VARCHAR(20) NOT NULL,
    Email VARCHAR(100),
    Address VARCHAR(200),
    JoinDate DATE NOT NULL
);

SELECT DB_NAME();
SELECT * FROM Members;
INSERT INTO Members (FullName, CNIC, Gender, DOB, Phone, Email, Address, JoinDate)
VALUES ('Test User', '12345-6789012-3', 'Male', '2000-01-01', '03001234567', 'test@gmail.com', 'Faisalabad', GETDATE());
SELECT * FROM Members;