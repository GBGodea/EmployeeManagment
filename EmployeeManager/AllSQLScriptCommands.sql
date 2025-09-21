CREATE DATABASE EmployeeDB;
GO

USE EmployeeDB;
GO

CREATE TABLE dbo.status (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.deps (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.posts (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.persons (
    id INT IDENTITY(1,1) PRIMARY KEY,
    first_name NVARCHAR(100) NULL,
    second_name NVARCHAR(100) NULL,
    last_name NVARCHAR(100) NULL,
    date_employ DATETIME NULL,
    date_uneploy DATETIME NULL,
    status INT NOT NULL FOREIGN KEY REFERENCES dbo.status(id),
    id_dep INT NOT NULL FOREIGN KEY REFERENCES dbo.deps(id),
    id_post INT NOT NULL FOREIGN KEY REFERENCES dbo.posts(id)
);
GO

INSERT INTO dbo.status (name) VALUES ('Active'), ('Inactive'), ('On Leave');
GO

INSERT INTO dbo.deps (name) VALUES ('IT Department'), ('Finance Department'), ('HR Department');
GO

INSERT INTO dbo.posts (name) VALUES ('Developer'), ('Accountant'), ('HR Manager');
GO

INSERT INTO dbo.persons (first_name, second_name, last_name, date_employ, date_uneploy, status, id_dep, id_post) VALUES
('Ivan', 'Ivanovich', 'Ivanov', '20220115', NULL, 1, 1, 1),
('Petr', 'Petrovich', 'Petrov', '20210312', '20230501', 2, 2, 2),
('Maria', 'Alexandrovna', 'Sidorova', '20230720', NULL, 1, 3, 3),
('Elena', 'Sergeevna', 'Kuznetsova', '20201101', '20240110', 2, 1, 1),
('Dmitri', 'Nikolaevich', 'Smirnov', '20190910', NULL, 1, 2, 2),
('Olga', 'Ivanovna', 'Popova', '20220630', NULL, 1, 3, 3),
('Sergey', 'Mikhailovich', 'Volkov', '20181205', '20221201', 2, 1, 1),
('Natalia', 'Petrovna', 'Lebedeva', '20211015', NULL, 3, 2, 2),
('Alexey', 'Vladimirovich', 'Ermakov', '20230101', NULL, 1, 3, 3),
('Irina', 'Petrovna', 'Morozova', '20200820', '20230601', 2, 1, 1);
GO

CREATE PROCEDURE sp_GetStatuses
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, name FROM dbo.status ORDER BY name;
END
GO

CREATE PROCEDURE sp_GetDepartments
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, name FROM dbo.deps ORDER BY name;
END
GO

CREATE PROCEDURE sp_GetPositions
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, name FROM dbo.posts ORDER BY name;
END
GO

CREATE PROCEDURE sp_GetEmployees
    @StatusId INT = NULL,
    @DepartmentId INT = NULL,
    @PositionId INT = NULL,
    @LastNameFilter NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.id,
        p.first_name,
        p.second_name,
        p.last_name,
        p.date_employ,
        p.date_uneploy,
        p.status,
        s.name as status_name,
        p.id_dep,
        d.name as dep_name,
        p.id_post,
        po.name as post_name
    FROM dbo.persons p
    INNER JOIN dbo.status s ON p.status = s.id
    INNER JOIN dbo.deps d ON p.id_dep = d.id
    INNER JOIN dbo.posts po ON p.id_post = po.id
    WHERE 
        (@StatusId IS NULL OR p.status = @StatusId) AND
        (@DepartmentId IS NULL OR p.id_dep = @DepartmentId) AND
        (@PositionId IS NULL OR p.id_post = @PositionId) AND
        (@LastNameFilter IS NULL OR p.last_name LIKE '%' + @LastNameFilter + '%')
    ORDER BY p.last_name, p.first_name, p.second_name;
END
GO

CREATE PROCEDURE sp_GetEmployeeStatistics
    @StatusId INT,
    @StartDate DATETIME,
    @EndDate DATETIME,
    @IsHired BIT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TempDates TABLE (Date DATETIME);
    DECLARE @CurrentDate DATETIME = @StartDate;
    WHILE @CurrentDate <= @EndDate
    BEGIN
        INSERT INTO @TempDates (Date) VALUES (@CurrentDate);
        SET @CurrentDate = DATEADD(DAY, 1, @CurrentDate);
    END

    IF @IsHired = 1
    BEGIN
        SELECT 
            td.Date,
            ISNULL(COUNT(p.id), 0) as EmployeeCount
        FROM @TempDates td
        LEFT JOIN dbo.persons p ON 
            CAST(p.date_employ AS DATE) = CAST(td.Date AS DATE) AND
            p.status = @StatusId AND
            p.date_employ IS NOT NULL
        GROUP BY td.Date
        ORDER BY td.Date;
    END
    ELSE
    BEGIN
        SELECT 
            td.Date,
            ISNULL(COUNT(p.id), 0) as EmployeeCount
        FROM @TempDates td
        LEFT JOIN dbo.persons p ON 
            CAST(p.date_uneploy AS DATE) = CAST(td.Date AS DATE) AND
            p.status = @StatusId AND
            p.date_uneploy IS NOT NULL
        GROUP BY td.Date
        ORDER BY td.Date;
    END
END
GO
