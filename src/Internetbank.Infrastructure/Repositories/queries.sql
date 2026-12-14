-- 1. CUSTOMER

-- Get customer by Id
SELECT Id, FName, LName, SSN, Email, PhoneNr, Address
FROM Customer
WHERE Id = @Id;

-- Get customer by SSN
SELECT Id, FName, LName, SSN, Email, PhoneNr, Address
FROM Customer
WHERE SSN = @SSN;

-- Get customer by Email
SELECT Id, FName, LName, SSN, Email, PhoneNr, Address
FROM Customer
WHERE Email = @Email;

-- Get all customers
SELECT Id, FName, LName, SSN, Email, PhoneNr, Address
FROM Customer
ORDER BY LName, FName;

-- Search customers by name, SSN, or email
SELECT Id, FName, LName, SSN, Email, PhoneNr, Address
FROM Customer
WHERE FName LIKE @Search
   OR LName LIKE @Search
   OR CONCAT(FName, ' ', LName) LIKE @Search
   OR SSN LIKE @Search
   OR Email LIKE @Search
ORDER BY LName, FName;

-- Create customer and return generated Id
INSERT INTO Customer (FName, LName, SSN, Email, PhoneNr, Address)
VALUES (@FName, @LName, @SSN, @Email, @PhoneNr, @Address);
SELECT LAST_INSERT_ID();

-- Update customer contact information
UPDATE Customer
SET Email   = @Email,
    Address = @Address,
    PhoneNr = @PhoneNr
WHERE Id = @Id;

-- Full customer update
UPDATE Customer
SET FName   = @FName,
    LName   = @LName,
    SSN     = @SSN,
    Email   = @Email,
    PhoneNr = @PhoneNr,
    Address = @Address
WHERE Id = @Id;

-- Delete customer
DELETE FROM Customer
WHERE Id = @Id;


-- 2. CUSTOMER LOGIN

-- Get login record by CustomerId
SELECT CustomerId, PasswordHash, LastLogin, FailedAttempts, LockedUntil, IsActive
FROM CustomerLogin
WHERE CustomerId = @CustomerId;

-- Get login record by Customer SSN
SELECT cl.CustomerId, cl.PasswordHash, cl.LastLogin, cl.FailedAttempts, cl.LockedUntil, cl.IsActive
FROM CustomerLogin cl
INNER JOIN Customer c ON c.Id = cl.CustomerId
WHERE c.SSN = @SSN;

-- Get login record by Customer Email
SELECT cl.CustomerId, cl.PasswordHash, cl.LastLogin, cl.FailedAttempts, cl.LockedUntil, cl.IsActive
FROM CustomerLogin cl
INNER JOIN Customer c ON c.Id = cl.CustomerId
WHERE c.Email = @Email;

-- Create customer login
INSERT INTO CustomerLogin (CustomerId, PasswordHash, LastLogin, FailedAttempts, LockedUntil, IsActive)
VALUES (@CustomerId, @PasswordHash, @LastLogin, @FailedAttempts, @LockedUntil, @IsActive);

-- Update login attempt state
UPDATE CustomerLogin
SET LastLogin      = @LastLogin,
    FailedAttempts = @FailedAttempts,
    LockedUntil    = @LockedUntil
WHERE CustomerId = @CustomerId;

-- Update password hash
UPDATE CustomerLogin
SET PasswordHash = @PasswordHash
WHERE CustomerId = @CustomerId;

-- Activate or deactivate customer login
UPDATE CustomerLogin
SET IsActive = @IsActive
WHERE CustomerId = @CustomerId;


-- 3. ADMIN & ADMIN LOGIN

-- Get admin by Id
SELECT Id, FName, LName, SSN, Email, Address
FROM Admin
WHERE Id = @Id;

-- Get admin by Email
SELECT Id, FName, LName, SSN, Email, Address
FROM Admin
WHERE Email = @Email;

-- Get admin by SSN
SELECT Id, FName, LName, SSN, Email, Address
FROM Admin
WHERE SSN = @SSN;

-- Get all admins
SELECT Id, FName, LName, SSN, Email, Address
FROM Admin
ORDER BY LName, FName;

-- Create admin and return generated Id
INSERT INTO Admin (FName, LName, SSN, Email, Address)
VALUES (@FName, @LName, @SSN, @Email, @Address);
SELECT LAST_INSERT_ID();

-- Update admin contact information
UPDATE Admin
SET Email   = @Email,
    Address = @Address
WHERE Id = @Id;

-- Delete admin
DELETE FROM Admin
WHERE Id = @Id;

-- Get admin login by AdminId
SELECT AdminId, PasswordHash, LastLogin, FailedAttempts, LockedUntil, IsActive
FROM AdminLogin
WHERE AdminId = @AdminId;

-- Get admin login by Admin Email
SELECT al.AdminId, al.PasswordHash, al.LastLogin, al.FailedAttempts, al.LockedUntil, al.IsActive
FROM AdminLogin al
INNER JOIN Admin a ON a.Id = al.AdminId
WHERE a.Email = @Email;

-- Get admin login by Admin SSN
SELECT al.AdminId, al.PasswordHash, al.LastLogin, al.FailedAttempts, al.LockedUntil, al.IsActive
FROM AdminLogin al
INNER JOIN Admin a ON a.Id = al.AdminId
WHERE a.SSN = @SSN;

-- Create admin login
INSERT INTO AdminLogin (AdminId, PasswordHash, LastLogin, FailedAttempts, LockedUntil, IsActive)
VALUES (@AdminId, @PasswordHash, @LastLogin, @FailedAttempts, @LockedUntil, @IsActive);

-- Update admin login attempt state
UPDATE AdminLogin
SET LastLogin      = @LastLogin,
    FailedAttempts = @FailedAttempts,
    LockedUntil    = @LockedUntil
WHERE AdminId = @AdminId;

-- Update admin password hash
UPDATE AdminLogin
SET PasswordHash = @PasswordHash
WHERE AdminId = @AdminId;

-- Activate or deactivate admin login
UPDATE AdminLogin
SET IsActive = @IsActive
WHERE AdminId = @AdminId;


-- 4. ACCOUNT

-- Get account by Id
SELECT Id, AccountNumber, AccountType, Balance, CreationDate, PrimaryOwnerId
FROM Account
WHERE Id = @Id;

-- Get account by AccountNumber
SELECT Id, AccountNumber, AccountType, Balance, CreationDate, PrimaryOwnerId
FROM Account
WHERE AccountNumber = @AccountNumber;

-- Get all accounts where customer is primary owner
SELECT Id, AccountNumber, AccountType, Balance, CreationDate, PrimaryOwnerId
FROM Account
WHERE PrimaryOwnerId = @PrimaryOwnerId
ORDER BY CreationDate, Id;

-- Get all accounts a customer has access to
SELECT a.Id, a.AccountNumber, a.AccountType, a.Balance, a.CreationDate, a.PrimaryOwnerId
FROM Account a
INNER JOIN AccountPermissions ap ON ap.AccountId = a.Id
WHERE ap.CustomerId = @CustomerId
ORDER BY ap.RoleId, a.Id;

-- Get accessible accounts with role and daily limit
SELECT a.Id            AS AccountId,
       a.AccountNumber,
       a.AccountType,
       a.Balance,
       a.CreationDate,
       a.PrimaryOwnerId,
       ap.RoleId,
       r.Name          AS RoleName,
       ap.DailyLimit
FROM Account a
INNER JOIN AccountPermissions ap ON ap.AccountId = a.Id
INNER JOIN Role r ON r.Id = ap.RoleId
WHERE ap.CustomerId = @CustomerId
ORDER BY ap.RoleId, a.Id;

-- Check if an account number already exists
SELECT EXISTS(
    SELECT 1 FROM Account WHERE AccountNumber = @AccountNumber
);

-- Create account and return generated Id
INSERT INTO Account (AccountNumber, AccountType, Balance, CreationDate, PrimaryOwnerId)
VALUES (@AccountNumber, @AccountType, @Balance, @CreationDate, @PrimaryOwnerId);
SELECT LAST_INSERT_ID();

-- Deposit money
UPDATE Account
SET Balance = Balance + @Amount
WHERE Id = @Id;

-- Withdraw money (only if balance is sufficient)
UPDATE Account
SET Balance = Balance - @Amount
WHERE Id = @Id
  AND Balance >= @Amount;

-- Lock accounts in consistent Id order before a transfer
SELECT Id, AccountNumber, AccountType, Balance, CreationDate, PrimaryOwnerId
FROM Account
WHERE Id IN (@FromAccountId, @ToAccountId)
ORDER BY Id ASC
FOR UPDATE;

-- Delete an empty account
DELETE FROM Account
WHERE Id = @Id
  AND Balance = 0;


-- 5. ACCOUNT PERMISSIONS

-- Get specific permission for a customer on an account
SELECT CustomerId, AccountId, RoleId, DailyLimit
FROM AccountPermissions
WHERE CustomerId = @CustomerId
  AND AccountId = @AccountId;

-- Get all permissions for an account
SELECT CustomerId, AccountId, RoleId, DailyLimit
FROM AccountPermissions
WHERE AccountId = @AccountId
ORDER BY RoleId, CustomerId;

-- Get all users with permissions on an account
SELECT ap.CustomerId,
       ap.AccountId,
       ap.RoleId,
       r.Name AS RoleName,
       ap.DailyLimit,
       c.FName,
       c.LName,
       c.SSN,
       c.Email
FROM AccountPermissions ap
INNER JOIN Customer c ON c.Id = ap.CustomerId
INNER JOIN Role r ON r.Id = ap.RoleId
WHERE ap.AccountId = @AccountId
ORDER BY ap.RoleId, c.LName, c.FName;

-- Get all permissions for a customer
SELECT CustomerId, AccountId, RoleId, DailyLimit
FROM AccountPermissions
WHERE CustomerId = @CustomerId;

-- Grant permission on an account
INSERT INTO AccountPermissions (CustomerId, AccountId, RoleId, DailyLimit)
VALUES (@CustomerId, @AccountId, @RoleId, @DailyLimit);

-- Update role and daily limit
UPDATE AccountPermissions
SET RoleId     = @RoleId,
    DailyLimit = @DailyLimit
WHERE CustomerId = @CustomerId
  AND AccountId = @AccountId;

-- Update daily limit
UPDATE AccountPermissions
SET DailyLimit = @DailyLimit
WHERE CustomerId = @CustomerId
  AND AccountId = @AccountId;

-- Revoke permission on an account
DELETE FROM AccountPermissions
WHERE CustomerId = @CustomerId
  AND AccountId = @AccountId;


-- 6. DEBIT CARD

-- Get debit card by Id
SELECT Id, AccountId, CustomerId, CardNumber, ExpireDate, CardStatus, DailyLimit, OnlinePurchase, ForeignPurchase
FROM DebitCard
WHERE Id = @Id;

-- Get debit card by CardNumber
SELECT Id, AccountId, CustomerId, CardNumber, ExpireDate, CardStatus, DailyLimit, OnlinePurchase, ForeignPurchase
FROM DebitCard
WHERE CardNumber = @CardNumber;

-- Get all debit cards linked to an account
SELECT Id, AccountId, CustomerId, CardNumber, ExpireDate, CardStatus, DailyLimit, OnlinePurchase, ForeignPurchase
FROM DebitCard
WHERE AccountId = @AccountId
ORDER BY Id;

-- Get all debit cards belonging to a customer
SELECT Id, AccountId, CustomerId, CardNumber, ExpireDate, CardStatus, DailyLimit, OnlinePurchase, ForeignPurchase
FROM DebitCard
WHERE CustomerId = @CustomerId
ORDER BY Id;

-- Check if a card number already exists
SELECT EXISTS(
    SELECT 1 FROM DebitCard WHERE CardNumber = @CardNumber
);

-- Create debit card and return generated Id
INSERT INTO DebitCard (AccountId, CustomerId, CardNumber, ExpireDate, CardStatus, DailyLimit, OnlinePurchase, ForeignPurchase)
VALUES (@AccountId, @CustomerId, @CardNumber, @ExpireDate, @CardStatus, @DailyLimit, @OnlinePurchase, @ForeignPurchase);
SELECT LAST_INSERT_ID();

-- Update debit card settings
UPDATE DebitCard
SET CardStatus      = @CardStatus,
    DailyLimit      = @DailyLimit,
    OnlinePurchase  = @OnlinePurchase,
    ForeignPurchase = @ForeignPurchase
WHERE Id = @Id;

-- Delete debit card
DELETE FROM DebitCard
WHERE Id = @Id;


-- 7. TRANSACTIONS

-- Get transaction by Id
SELECT Id, FromAccountId, ToAccountId, ExternalSource, Amount, TransactionDate, Message, TransactionType, InitiatedByCustomerId, InitiatedByAdminId
FROM Transactions
WHERE Id = @Id;

-- Get transaction history for an account (paginated)
SELECT Id, FromAccountId, ToAccountId, ExternalSource, Amount, TransactionDate, Message, TransactionType, InitiatedByCustomerId, InitiatedByAdminId
FROM Transactions
WHERE FromAccountId = @AccountId
   OR ToAccountId = @AccountId
ORDER BY TransactionDate DESC, Id DESC
LIMIT @Limit OFFSET @Offset;

-- Get transactions for an account within a date range
SELECT Id, FromAccountId, ToAccountId, ExternalSource, Amount, TransactionDate, Message, TransactionType, InitiatedByCustomerId, InitiatedByAdminId
FROM Transactions
WHERE (FromAccountId = @AccountId OR ToAccountId = @AccountId)
  AND TransactionDate >= @FromDate
  AND TransactionDate < @ToDate
ORDER BY TransactionDate DESC, Id DESC;

-- Get all transactions initiated by a specific customer
SELECT Id, FromAccountId, ToAccountId, ExternalSource, Amount, TransactionDate, Message, TransactionType, InitiatedByCustomerId, InitiatedByAdminId
FROM Transactions
WHERE InitiatedByCustomerId = @CustomerId
ORDER BY TransactionDate DESC, Id DESC
LIMIT @Limit OFFSET @Offset;

-- Get all transactions initiated by a specific admin
SELECT Id, FromAccountId, ToAccountId, ExternalSource, Amount, TransactionDate, Message, TransactionType, InitiatedByCustomerId, InitiatedByAdminId
FROM Transactions
WHERE InitiatedByAdminId = @AdminId
ORDER BY TransactionDate DESC, Id DESC
LIMIT @Limit OFFSET @Offset;

-- Calculate daily outgoing total for a customer on an account
SELECT COALESCE(SUM(Amount), 0)
FROM Transactions
WHERE FromAccountId = @AccountId
  AND InitiatedByCustomerId = @CustomerId
  AND TransactionDate >= @StartOfDayUtc
  AND TransactionDate < @EndOfDayUtc;

-- Record a new transaction and return generated Id
INSERT INTO Transactions (FromAccountId, ToAccountId, ExternalSource, Amount, TransactionDate, Message, TransactionType, InitiatedByCustomerId, InitiatedByAdminId)
VALUES (@FromAccountId, @ToAccountId, @ExternalSource, @Amount, @TransactionDate, @Message, @TransactionType, @InitiatedByCustomerId, @InitiatedByAdminId);
SELECT LAST_INSERT_ID();


-- 8. ROLE

-- Get all roles
SELECT Id, Name
FROM Role
ORDER BY Id;


-- 9. TRANSACTIONAL WORKFLOWS

-- Internal transfer between two accounts
START TRANSACTION;

SELECT Id, Balance
FROM Account
WHERE Id IN (@FromAccountId, @ToAccountId)
ORDER BY Id ASC
FOR UPDATE;

UPDATE Account
SET Balance = Balance - @Amount
WHERE Id = @FromAccountId
  AND Balance >= @Amount;

UPDATE Account
SET Balance = Balance + @Amount
WHERE Id = @ToAccountId;

INSERT INTO Transactions (FromAccountId, ToAccountId, ExternalSource, Amount, TransactionDate, Message, TransactionType, InitiatedByCustomerId, InitiatedByAdminId)
VALUES (@FromAccountId, @ToAccountId, NULL, @Amount, @TransactionDate, @Message, @TransactionType, @InitiatedByCustomerId, @InitiatedByAdminId);

COMMIT;

-- Create account and assign owner permission
START TRANSACTION;

INSERT INTO Account (AccountNumber, AccountType, Balance, CreationDate, PrimaryOwnerId)
VALUES (@AccountNumber, @AccountType, @Balance, @CreationDate, @PrimaryOwnerId);

INSERT INTO AccountPermissions (CustomerId, AccountId, RoleId, DailyLimit)
VALUES (@PrimaryOwnerId, LAST_INSERT_ID(), 1, NULL);

COMMIT;
