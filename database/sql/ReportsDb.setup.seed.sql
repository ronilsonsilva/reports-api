IF DB_ID('ReportsDb') IS NULL
BEGIN
  CREATE DATABASE ReportsDb;
END
GO

USE ReportsDb;
GO

IF OBJECT_ID('dbo.Reports','U') IS NULL
BEGIN
  CREATE TABLE dbo.Reports
  (
      Id INT IDENTITY(1,1) PRIMARY KEY,
      Title NVARCHAR(200) NOT NULL,
      Content NVARCHAR(MAX) NOT NULL,
      Status NVARCHAR(50) NOT NULL,
      CreatedDate DATETIME NOT NULL CONSTRAINT DF_Reports_CreatedDate DEFAULT (GETUTCDATE())
  );
END
GO

IF OBJECT_ID('dbo.usp_GetReportsByStatus','P') IS NOT NULL
    DROP PROCEDURE dbo.usp_GetReportsByStatus;
GO

CREATE PROCEDURE dbo.usp_GetReportsByStatus
    @Status NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Title, Content, Status, CreatedDate
    FROM dbo.Reports WITH (NOLOCK)
    WHERE Status = @Status
    ORDER BY CreatedDate DESC;
END
GO



USE ReportsDb;
GO

-- (Opcional, mas recomendado) Garante DEFAULT para Status
IF NOT EXISTS (
    SELECT 1
    FROM sys.default_constraints dc
    JOIN sys.columns c ON c.default_object_id = dc.object_id
    JOIN sys.tables  t ON t.object_id = c.object_id
    WHERE t.name = 'Reports' AND c.name = 'Status'
)
BEGIN
    ALTER TABLE dbo.Reports
    ADD CONSTRAINT DF_Reports_Status DEFAULT ('Active') FOR Status;
END
GO

-- Seed de 100 registros
DECLARE @rows int = 100;

;WITH N AS (
    SELECT TOP (@rows) ROW_NUMBER() OVER (ORDER BY (SELECT 1)) AS n
    FROM sys.all_objects
)
INSERT INTO dbo.Reports (Title, Content, Status, CreatedDate)
SELECT
    CONCAT(
        CASE ABS(CHECKSUM(NEWID())) % 6
            WHEN 0 THEN 'Daily'
            WHEN 1 THEN 'Weekly'
            WHEN 2 THEN 'Monthly'
            WHEN 3 THEN 'Incident'
            WHEN 4 THEN 'KPI'
            ELSE 'Ops'
        END,
        ' Report #', n
    ) AS Title,
    CONCAT(
        'Mock content paragraph ', n, '. ',
        CASE ABS(CHECKSUM(NEWID())) % 5
            WHEN 0 THEN 'All systems nominal.'
            WHEN 1 THEN 'Degraded performance observed.'
            WHEN 2 THEN 'Action items pending.'
            WHEN 3 THEN 'Follow-up required.'
            ELSE 'No anomalies detected.'
        END,
        ' Ref ', ABS(CHECKSUM(NEWID())) % 100000
    ) AS Content,
    CASE WHEN ABS(CHECKSUM(NEWID())) % 2 = 0 THEN 'Active' ELSE 'Archived' END AS Status,
    CAST(
        DATEADD(MINUTE, ABS(CHECKSUM(NEWID())) % 1440,
            DATEADD(DAY, -ABS(CHECKSUM(NEWID())) % 180, SYSUTCDATETIME())
        ) AS datetime
    ) AS CreatedDate
FROM N;
GO

