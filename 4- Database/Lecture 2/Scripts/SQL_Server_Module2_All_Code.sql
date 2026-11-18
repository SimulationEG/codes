/* =====================================================================
   SQL Server · Module 2 · Code
   Run it section by section. Statements marked ✗ fail on purpose.
   ===================================================================== */


/* =====================================================================
   PART 3 · T-SQL BASICS
   ===================================================================== */

-- ── Slide 7 · Variables and Their Lifetime ─────────────────────────────
DECLARE @Name  NVARCHAR(100) = N'Ali';  -- with a value
DECLARE @Count INT;                     -- starts as NULL

SET @Count = 5;                         -- one variable
SELECT @Name = N'Mona', @Count = 10;    -- many at once

PRINT @Name;                            -- Mona
GO                                      -- batch ends here

PRINT @Name;   -- ✗ Msg 137: Must declare the scalar variable "@Name".
GO

-- ── Slide 8 · Global Variables: The @@ Functions ───────────────────────
UPDATE Demo SET Id = Id + 1;
SELECT @@ROWCOUNT AS RowsChanged;

SELECT @@SERVERNAME, @@VERSION;
GO


/* =====================================================================
   PART 4 · NUMERIC TYPES
   ===================================================================== */

-- ── Slide 12 · Integer Types in Action ─────────────────────────────────
DECLARE @IsActive      BIT      = 1;            -- 0, 1 or NULL           · 1 byte per 8 BIT columns
DECLARE @Level         TINYINT  = 3;            -- 0 .. 255               · 1 byte
DECLARE @Seats         SMALLINT = 120;          -- -32,768 .. 32,767      · 2 bytes
DECLARE @EnrolledCount INT      = 45000;        -- about ±2.1 billion     · 4 bytes
DECLARE @TotalViews    BIGINT   = 9876543210;   -- about ±9.2 quintillion · 8 bytes

SELECT @IsActive AS IsActive, @Level AS Level, @Seats AS Seats,
       @EnrolledCount AS EnrolledCount, @TotalViews AS TotalViews;
GO

-- ── Slide 13 · DECIMAL(p, s): Exact Numbers ────────────────────────────
DECLARE @Price DECIMAL(10,2) = 125.678;
SELECT @Price;                 -- 125.68  (rounded to 2 places)
GO

-- ── Slide 15 · FLOAT: Approximate Numbers ──────────────────────────────
DECLARE @A FLOAT = 0.1;
DECLARE @B FLOAT = 0.2;

SELECT @A + @B AS Total;       -- looks like 0.3

SELECT IIF(@A + @B = 0.3,
           'Equal', 'Not equal');  -- Not equal
GO


/* =====================================================================
   PART 5 · DATE & TIME
   ===================================================================== */

-- ── Slide 19 · All Date & Time Types in One Script ─────────────────────
-- Declare one variable of each type
DECLARE @BirthDate   DATE              = '2000-05-15';
DECLARE @StartTime   TIME(0)           = '14:30:00';
DECLARE @CreatedAt   DATETIME2(3)      = '2026-11-04 14:30:25.123';
DECLARE @MeetingTime DATETIMEOFFSET(3) = '2026-11-04 14:30:00.000 +02:00';
DECLARE @Old         DATETIME          = '2026-11-04T12:30:00.125';

SELECT @BirthDate AS BirthDate, @StartTime AS StartTime,
       @CreatedAt AS CreatedAt, @MeetingTime AS MeetingTime,
       @Old AS OldDateTime;

PRINT CONCAT('Birth date: ', @BirthDate);
PRINT CONCAT('Meeting at: ', @MeetingTime);

-- Right now, three ways
SELECT SYSDATETIME(), SYSUTCDATETIME(), SYSDATETIMEOFFSET();
GO

-- ── Slide 21 · DATETIMEOFFSET: Time + UTC Offset ───────────────────────
DECLARE @MeetingTime DATETIMEOFFSET(3) =
    '2026-11-04 14:30:00.000 +02:00';
SELECT @MeetingTime;           -- ... 14:30:00.000 +02:00

SELECT SWITCHOFFSET(@MeetingTime, '+00:00');
-- 2026-11-04 12:30:00.000 +00:00
GO

-- ── Slide 22 · DATETIME vs DATETIME2: Precision ────────────────────────
DECLARE @Old DATETIME     = '2026-11-04T12:30:00.125';
DECLARE @New DATETIME2(3) = '2026-11-04T12:30:00.125';

SELECT @Old, @New;             -- .127 | .125
GO


/* =====================================================================
   PART 6 · STRING TYPES
   ===================================================================== */

-- ── String variables ───────────────────────────────────────────────────
DECLARE @CountryCode CHAR(2)       = 'EG';                 -- fixed length, no Unicode
DECLARE @Email       VARCHAR(320)  = 'ali@lms.eg';         -- variable length, no Unicode
DECLARE @Gender      NCHAR(1)      = N'M';                 -- fixed length, Unicode
DECLARE @FullName    NVARCHAR(100) = N'أحمد حسن';          -- variable length, Unicode (N prefix!)
DECLARE @Bio         NVARCHAR(MAX) = N'A very long text…'; -- up to about 2 GB
GO

-- ── Slide 24 · CHAR vs VARCHAR ─────────────────────────────────────────
DECLARE @Name CHAR(10) = 'Ali';
SELECT LEN(@Name) AS Characters,
       DATALENGTH(@Name) AS Bytes;
-- Characters 3 · Bytes 10
GO

DECLARE @Name VARCHAR(10) = 'Ali';
SELECT LEN(@Name) AS Characters,
       DATALENGTH(@Name) AS Bytes;
-- Characters 3 · Bytes 3
GO

-- ── Slide 25 · Collation: What Does It Do? ─────────────────────────────
SELECT CASE WHEN 'ALI' = 'ali' COLLATE Latin1_General_CI_AS
            THEN 'equal' ELSE 'different' END;   -- equal

SELECT CASE WHEN 'ALI' = 'ali' COLLATE Latin1_General_CS_AS
            THEN 'equal' ELSE 'different' END;   -- different
GO

-- ── Slide 29 · NCHAR vs NVARCHAR ───────────────────────────────────────
DECLARE @Name NCHAR(10) = N'Ali';
SELECT DATALENGTH(@Name);      -- 20
GO

SELECT DATALENGTH(CAST(N'Ali'  AS NVARCHAR(10)));  -- 6
SELECT DATALENGTH(CAST(N'أحمد' AS NVARCHAR(10)));  -- 8
GO


/* =====================================================================
   PART 7 · CREATE A DATABASE
   ===================================================================== */

-- ── Slide 39 · CREATE DATABASE With File Options ───────────────────────
USE master;
GO
CREATE DATABASE SimulationDB
ON PRIMARY
(
    NAME       = SimulationDB_Data,
    FILENAME   = 'C:\SQLData\SimulationDB.mdf',   -- change the paths for your instance
    SIZE       = 100MB,
    MAXSIZE    = 1GB,
    FILEGROWTH = 64MB
)
LOG ON
(
    NAME       = SimulationDB_Log,
    FILENAME   = 'C:\SQLData\SimulationDB.ldf',
    SIZE = 50MB, MAXSIZE = 500MB, FILEGROWTH = 64MB
);
GO

USE SimulationDB;
GO


/* =====================================================================
   PART 9 · TABLES & CONSTRAINTS
   ===================================================================== */

-- ── Slide 55 · Users: The Basic Constraints ────────────────────────────
CREATE TABLE Users
(
    Id BIGINT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Users PRIMARY KEY,
    Email NVARCHAR(320) NOT NULL
        CONSTRAINT UQ_Users_Email UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(30) NULL,
    LastLoginAtUtc DATETIME2(3) NULL,
    CreatedAtUtc DATETIME2(3) NOT NULL
        CONSTRAINT DF_Users_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
    UpdatedAtUtc DATETIME2(3) NOT NULL
        CONSTRAINT DF_Users_UpdatedAtUtc DEFAULT SYSUTCDATETIME(),
    Status TINYINT NOT NULL
        CONSTRAINT DF_Users_Status DEFAULT 1
        CONSTRAINT CK_Users_Status CHECK (Status IN (1, 2, 3)),
    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Users_IsDeleted DEFAULT 0
);
GO

-- ── Slide 56 · Two Ways to Define Constraints in CREATE TABLE ──────────
-- 1) Column-level (inline)
CREATE TABLE Students
(
    Id    INT PRIMARY KEY,
    Age   INT CHECK (Age >= 18),
    Email VARCHAR(100) UNIQUE
);
GO
DROP TABLE Students;
GO

-- 2) Table-level (out-of-line)
CREATE TABLE Students
(
    Id    INT,
    Age   INT,
    Email VARCHAR(100),

    CONSTRAINT PK_Students PRIMARY KEY (Id),
    CONSTRAINT CK_Students_Age CHECK (Age >= 18),
    CONSTRAINT UQ_Students_Email UNIQUE (Email)
);
GO

-- ── Slide 57 · Roles: A Table-Level Primary Key ────────────────────────
CREATE TABLE Roles (
    Id               SMALLINT       NOT NULL,
    Name             NVARCHAR(256)  NULL,
    NormalizedName   NVARCHAR(256)  NULL,
    ConcurrencyStamp NVARCHAR(MAX)  NULL,
    CONSTRAINT PK_Roles PRIMARY KEY (Id)
);
GO

-- ── Departments (Programs' FOREIGN KEY points to it) ───────────────────
CREATE TABLE Departments (
    Id           INT            NOT NULL
        CONSTRAINT PK_Departments PRIMARY KEY,
    Code         VARCHAR(20)    NOT NULL
        CONSTRAINT UQ_Departments_Code UNIQUE,
    Name         NVARCHAR(150)  NOT NULL,
    Description  NVARCHAR(1000) NULL,
    IsActive     BIT            NOT NULL
        CONSTRAINT DF_Departments_IsActive DEFAULT 1,
    CreatedAtUtc DATETIME2      NOT NULL,
    IsDeleted    BIT            NOT NULL
        CONSTRAINT DF_Departments_IsDeleted DEFAULT 0
);
GO

-- ── Slide 58 · Programs: The First Foreign Key ─────────────────────────
CREATE TABLE Programs
(
    Id              INT IDENTITY(1,1) NOT NULL,
    DepartmentId    INT NOT NULL,
    Code            VARCHAR(30) NOT NULL,
    Name            NVARCHAR(200) NOT NULL,
    DurationTerms   TINYINT NOT NULL,
    RequiredCredits DECIMAL(6,2) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Programs_IsActive DEFAULT 1,
    CONSTRAINT PK_Programs PRIMARY KEY (Id),
    CONSTRAINT UQ_Programs_Department_Code UNIQUE (DepartmentId, Code),
    CONSTRAINT CK_Programs_DurationTerms CHECK (DurationTerms > 0),
    CONSTRAINT CK_Programs_RequiredCredits CHECK (RequiredCredits > 0),
    CONSTRAINT FK_Programs_Departments
        FOREIGN KEY (DepartmentId)
        REFERENCES Departments(Id)
);
GO

-- ── Slide 59 · UserRoles: The Link Table ───────────────────────────────
-- the primary key column (Id) is written first
CREATE TABLE UserRoles (
    Id               BIGINT IDENTITY(1,1) NOT NULL,
    UserId           BIGINT       NOT NULL,
    RoleId           SMALLINT     NOT NULL,
    AssignedAtUtc    DATETIME2(0) NOT NULL
        CONSTRAINT DF_UserRoles_AssignedAtUtc DEFAULT SYSUTCDATETIME(),
    AssignedByUserId BIGINT       NULL,
    IsDeleted        BIT          NOT NULL
        CONSTRAINT DF_UserRoles_IsDeleted DEFAULT 0,
    CONSTRAINT PK_UserRoles PRIMARY KEY (Id),
    CONSTRAINT FK_UserRoles_Users FOREIGN KEY (UserId)
        REFERENCES Users(Id),
    CONSTRAINT FK_UserRoles_Roles FOREIGN KEY (RoleId)
        REFERENCES Roles(Id),
    CONSTRAINT FK_UserRoles_AssignedBy FOREIGN KEY (AssignedByUserId)
        REFERENCES Users(Id)
);
GO

-- ── Slide 60 · ProgramMemberships: Putting It Together ─────────────────
CREATE TABLE ProgramMemberships
(
    Id          BIGINT IDENTITY(1,1) NOT NULL,
    StudentId   BIGINT NOT NULL,
    ProgramId   INT    NOT NULL,
    JoinedAtUtc DATETIME2(3) NOT NULL
        CONSTRAINT DF_Memberships_JoinedAtUtc DEFAULT SYSUTCDATETIME(),
    IsActive    BIT NOT NULL CONSTRAINT DF_Memberships_IsActive DEFAULT 1,
    EndedAtUtc  DATETIME2(3) NULL,
    IsDeleted   BIT NOT NULL CONSTRAINT DF_Memberships_IsDeleted DEFAULT 0,
    CONSTRAINT PK_ProgramMemberships PRIMARY KEY (Id),
    CONSTRAINT FK_Memberships_Users FOREIGN KEY (StudentId)
        REFERENCES Users(Id),
    CONSTRAINT FK_Memberships_Programs FOREIGN KEY (ProgramId)
        REFERENCES Programs(Id),
    CONSTRAINT CK_Memberships_Dates
        CHECK (EndedAtUtc IS NULL OR EndedAtUtc >= JoinedAtUtc)
);
GO

-- (don't explain the index here)
CREATE UNIQUE INDEX UX_Memberships_Active
ON ProgramMemberships (StudentId, ProgramId)
WHERE IsActive = 1 AND IsDeleted = 0;
GO


/* =====================================================================
   ALTER TABLE · REFERENCE
   Runs on its own demo tables, so it doesn't touch the LMS tables.
   ===================================================================== */

-- ── Demo tables ────────────────────────────────────────────────────────
CREATE TABLE AlterParent (
    Id   INT NOT NULL CONSTRAINT PK_AlterParent PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);
CREATE TABLE AlterDemo (
    Id        INT IDENTITY(1,1) NOT NULL,
    ParentId  INT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    LastName  NVARCHAR(50) NOT NULL,
    Email     VARCHAR(100) NULL,
    Price     DECIMAL(8,2) NULL,
    OldColumn INT NULL
);
INSERT AlterParent VALUES (1, N'Parent 1'), (2, N'Parent 2');
INSERT AlterDemo (ParentId, FirstName, LastName, Email, Price)
VALUES (1, N'Ahmed', N'Hassan', 'ahmed@lms.eg', 100),
       (2, N'Mona',  N'Adel',   'mona@lms.eg',  250);
GO

-- ── 1) ADD columns ─────────────────────────────────────────────────────
-- NULL column: instant, old rows = NULL
ALTER TABLE AlterDemo ADD MiddleName NVARCHAR(50) NULL;

-- NOT NULL column: needs a DEFAULT for the old rows
ALTER TABLE AlterDemo ADD IsActive BIT NOT NULL
    CONSTRAINT DF_AlterDemo_IsActive DEFAULT 1;

-- NULL column + DEFAULT: WITH VALUES fills the old rows too (otherwise they stay NULL)
ALTER TABLE AlterDemo ADD Score INT NULL
    CONSTRAINT DF_AlterDemo_Score DEFAULT 0 WITH VALUES;

-- several columns in one statement
ALTER TABLE AlterDemo ADD
    City    NVARCHAR(50) NULL,
    Country NVARCHAR(50) NULL;

-- computed column (calculated from other columns); PERSISTED stores it
ALTER TABLE AlterDemo ADD FullName AS (FirstName + N' ' + LastName) PERSISTED;

-- a column with its own constraint, written inline
ALTER TABLE AlterDemo ADD Age TINYINT NULL
    CONSTRAINT CK_AlterDemo_Age CHECK (Age BETWEEN 16 AND 100);
GO

-- ── 2) ALTER COLUMN ────────────────────────────────────────────────────
-- bigger size (always repeat NULL / NOT NULL)
ALTER TABLE AlterDemo ALTER COLUMN Email VARCHAR(320) NULL;

-- another type (fails if a value can't convert)
ALTER TABLE AlterDemo ALTER COLUMN Price DECIMAL(10,2) NULL;
GO

-- ── 3) DROP columns ────────────────────────────────────────────────────
ALTER TABLE AlterDemo DROP COLUMN OldColumn;

-- several at once, no error if they don't exist (SQL Server 2016+)
ALTER TABLE AlterDemo DROP COLUMN IF EXISTS City, Country;

-- a column with a DEFAULT / CHECK: drop the constraint first
ALTER TABLE AlterDemo DROP CONSTRAINT DF_AlterDemo_Score;
ALTER TABLE AlterDemo DROP COLUMN Score;
GO

-- ── 4) RENAME with sp_rename ───────────────────────────────────────────
EXEC sp_rename 'AlterDemo.MiddleName', 'SecondName', 'COLUMN';          -- column
EXEC sp_rename 'CK_AlterDemo_Age', 'CK_AlterDemo_AgeRange', 'OBJECT';   -- constraint
GO

-- ── 5) ADD constraints ─────────────────────────────────────────────────
-- PRIMARY KEY (clustered by default; NONCLUSTERED is possible)
ALTER TABLE AlterDemo ADD CONSTRAINT PK_AlterDemo PRIMARY KEY CLUSTERED (Id);

-- UNIQUE (one or more columns)
ALTER TABLE AlterDemo ADD CONSTRAINT UQ_AlterDemo_Email UNIQUE (Email);
ALTER TABLE AlterDemo ADD CONSTRAINT UQ_AlterDemo_Name  UNIQUE (FirstName, LastName);

-- CHECK
ALTER TABLE AlterDemo ADD CONSTRAINT CK_AlterDemo_Price CHECK (Price >= 0);

-- DEFAULT for an existing column
ALTER TABLE AlterDemo ADD CONSTRAINT DF_AlterDemo_Price DEFAULT (0) FOR Price;

-- FOREIGN KEY with the referential actions
ALTER TABLE AlterDemo ADD CONSTRAINT FK_AlterDemo_Parent
    FOREIGN KEY (ParentId) REFERENCES AlterParent (Id)
    ON DELETE SET NULL          -- NO ACTION (default) · CASCADE · SET NULL · SET DEFAULT
    ON UPDATE CASCADE;

-- add a constraint WITHOUT checking the existing rows (it is then NOT trusted)
ALTER TABLE AlterDemo WITH NOCHECK
    ADD CONSTRAINT CK_AlterDemo_Email CHECK (Email LIKE '%@%');
GO

-- ── 6) DISABLE / ENABLE / RE-CHECK constraints (CHECK and FOREIGN KEY) ─
ALTER TABLE AlterDemo NOCHECK CONSTRAINT CK_AlterDemo_Price;            -- off: bad rows can get in
ALTER TABLE AlterDemo CHECK CONSTRAINT CK_AlterDemo_Price;              -- on again, old rows NOT re-tested
ALTER TABLE AlterDemo WITH CHECK CHECK CONSTRAINT CK_AlterDemo_Price;   -- on + re-test → trusted

ALTER TABLE AlterDemo NOCHECK CONSTRAINT ALL;                           -- every CHECK / FK on the table
ALTER TABLE AlterDemo WITH CHECK CHECK CONSTRAINT ALL;
GO

-- ── 7) DROP constraints ────────────────────────────────────────────────
ALTER TABLE AlterDemo DROP CONSTRAINT CK_AlterDemo_Email;
ALTER TABLE AlterDemo DROP CONSTRAINT IF EXISTS UQ_AlterDemo_Name;     -- SQL Server 2016+
GO


/* =====================================================================
   PART 10 · SCHEMAS
   ===================================================================== */

-- ── Slide 84 · Run It: Create a Schema and Move a Table ────────────────
-- Departments was created without a schema, so it lives in dbo
CREATE SCHEMA academic;     -- must be alone
GO                          -- in its batch

ALTER SCHEMA academic
    TRANSFER dbo.Departments;

SELECT * FROM academic.Departments;   -- ✓
SELECT * FROM dbo.Departments;        -- ✗ Msg 208
GO

-- cannot drop a schema while there are objects inside it
