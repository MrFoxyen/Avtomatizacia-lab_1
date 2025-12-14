USE CalculatorDB;
GO

IF OBJECT_ID('dbo.TestCases','U') IS NOT NULL
    DROP TABLE dbo.TestCases;
GO

CREATE TABLE dbo.TestCases (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Expression NVARCHAR(MAX) NOT NULL,
    ExpectedResult NVARCHAR(255) NOT NULL
);
GO

-- Основні + унікальні додаткові тести
INSERT INTO dbo.TestCases (Expression, ExpectedResult) VALUES
('2+2', '4'),
('10/2', '5'),
('(3+2)*4', '20'),
('+5', '5'),
('-7', '-7'),
('5/0', 'Error 09'),
('(3+5', 'Error 01'),
('3$5', 'Error 02'),
('3+*+3', 'Error 03'),
('3++5', 'Error 04'),
('12/', 'Error 05'),
('9999999999999+1', 'Error 06'),
(CAST(REPLICATE('1', 66000) AS NVARCHAR(MAX)), 'Error 07'),
('1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1', 'Error 08'),

-- Унікальні додаткові 4.3.*
('((((1+2))))', 'Error 01'),      -- Глибина вкладеності > 3
('m5 + p3', '-2'),                 -- Унарні m/p
('10 / 3 mod 2', '1'),            -- Оператори / та mod
('(   3 +  5  ) * 2', '16'),      -- Пропуски у виразі
('{1+2}', 'Error 02');             -- Неправильні дужки
GO

