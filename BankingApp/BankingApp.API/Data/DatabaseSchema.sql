CREATE TABLE Employees (
    EmployeeId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeName NVARCHAR(100) NOT NULL,
    Password NVARCHAR(100) NOT NULL
);

CREATE TABLE Accounts (
    AccountNo INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Balance DECIMAL(18, 2) NOT NULL,
    Status NVARCHAR(50) NOT NULL
);

CREATE TABLE Transactions (
    TransactionId INT PRIMARY KEY IDENTITY(1,1),
    AccountNo INT NOT NULL,
    Balance DECIMAL(18, 2) NOT NULL,
    TransactionType NVARCHAR(50) NOT NULL,
    DateTime DATETIME NOT NULL,
    FOREIGN KEY (AccountNo) REFERENCES Accounts(AccountNo)
);

CREATE TABLE UserOfflineTransactions (
    TransactionId INT PRIMARY KEY IDENTITY(1,1),
    AccountNo INT NOT NULL,
    Amount DECIMAL(18, 2) NOT NULL,
    TransactionType NVARCHAR(50) NOT NULL,
    DateTime DATETIME NOT NULL,
    FOREIGN KEY (AccountNo) REFERENCES Accounts(AccountNo)
);

CREATE TABLE Transfers (
    TransferId INT PRIMARY KEY IDENTITY(1,1),
    FromAccountNo INT NOT NULL,
    ToAccountNo INT NOT NULL,
    Amount DECIMAL(18, 2) NOT NULL,
    DateTime DATETIME NOT NULL,
    FOREIGN KEY (FromAccountNo) REFERENCES Accounts(AccountNo),
    FOREIGN KEY (ToAccountNo) REFERENCES Accounts(AccountNo)
);