
IF DB_ID(N'CalcTestsDb') IS NULL
    CREATE DATABASE CalcTestsDb;
GO
USE CalcTestsDb;
GO

IF OBJECT_ID(N'dbo.AddTestCases', N'U') IS NOT NULL
    DROP TABLE dbo.AddTestCases;
GO

CREATE TABLE dbo.AddTestCases
(
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    TestName      NVARCHAR(150) NOT NULL,   -- опис тесту (показується в Test Explorer)
    A             BIGINT        NOT NULL,   -- вхідний параметр a
    B             BIGINT        NOT NULL,   -- вхідний параметр b
    ExpectedResult BIGINT       NULL,       -- очікувана сума (NULL, якщо очікується виняток)
    ExpectedError NVARCHAR(10)  NULL        -- NULL = успіх; 'ERROR_06' = ArgumentOutOfRangeException
);
GO

INSERT INTO dbo.AddTestCases (TestName, A, B, ExpectedResult, ExpectedError) VALUES
-- ---------- Коректні дані: сума в межах int ----------
(N'Два додатні числа: 2 + 3',                         2,           3,           5,           NULL),
(N'Нулі: 0 + 0',                                      0,           0,           0,           NULL),
(N'Два від''ємні числа: -5 + -7',                     -5,          -7,          -12,         NULL),
(N'Різні знаки: -5 + 7',                              -5,          7,           2,           NULL),
(N'Різні знаки: 5 + -7',                              5,           -7,          -2,          NULL),
(N'Взаємно протилежні: 100 + -100',                   100,         -100,        0,           NULL),
-- ---------- Граничні значення (в межах діапазону) ----------
(N'a = int.MaxValue, b = 0',                          2147483647,  0,           2147483647,  NULL),
(N'a = int.MinValue, b = 0',                          -2147483648, 0,           -2147483648, NULL),
(N'a = 0, b = int.MaxValue',                          0,           2147483647,  2147483647,  NULL),
(N'a = 0, b = int.MinValue',                          0,           -2147483648, -2147483648, NULL),
(N'int.MaxValue + int.MinValue = -1',                 2147483647,  -2147483648, -1,          NULL),
(N'int.MaxValue + (-1)',                              2147483647,  -1,          2147483646,  NULL),
(N'int.MinValue + 1',                                 -2147483648, 1,           -2147483647, NULL),
(N'Сума рівно int.MaxValue: 1 + (int.MaxValue-1)',    1,           2147483646,  2147483647,  NULL),
(N'Сума рівно int.MinValue: -1 + (int.MinValue+1)',   -1,          -2147483647, -2147483648, NULL),
-- ---------- Переповнення суми (a, b в межах int, а сума - ні) ----------
(N'Сума > int.MaxValue: int.MaxValue + 1',            2147483647,  1,           NULL,        N'ERROR_06'),
(N'Сума > int.MaxValue: 1 + int.MaxValue',            1,           2147483647,  NULL,        N'ERROR_06'),
(N'Сума > int.MaxValue: int.MaxValue + int.MaxValue', 2147483647,  2147483647,  NULL,        N'ERROR_06'),
(N'Сума < int.MinValue: int.MinValue + (-1)',         -2147483648, -1,          NULL,        N'ERROR_06'),
(N'Сума < int.MinValue: -1 + int.MinValue',           -1,          -2147483648, NULL,        N'ERROR_06'),
(N'Сума < int.MinValue: int.MinValue + int.MinValue', -2147483648, -2147483648, NULL,        N'ERROR_06'),
-- ---------- Параметр a поза діапазоном int ----------
(N'a = int.MaxValue + 1, b = 0',                      2147483648,  0,           NULL,        N'ERROR_06'),
(N'a = int.MinValue - 1, b = 0',                      -2147483649, 0,           NULL,        N'ERROR_06'),
(N'a = long.MaxValue, b = 1',                         9223372036854775807, 1,   NULL,        N'ERROR_06'),
(N'a = long.MinValue, b = 1',                         -9223372036854775807-1, 1, NULL,       N'ERROR_06'),
(N'a поза int, але a + b у межах int (a=2147483648, b=-1)', 2147483648, -1,     NULL,        N'ERROR_06'),
-- ---------- Параметр b поза діапазоном int ----------
(N'a = 0, b = int.MaxValue + 1',                      0,           2147483648,  NULL,        N'ERROR_06'),
(N'a = 0, b = int.MinValue - 1',                      0,           -2147483649, NULL,        N'ERROR_06'),
(N'a = 1, b = long.MaxValue',                         1,           9223372036854775807, NULL, N'ERROR_06'),
(N'a = 1, b = long.MinValue',                         1,           -9223372036854775807-1, NULL, N'ERROR_06'),
(N'b поза int, але a + b у межах int (a=-1, b=2147483648)', -1,    2147483648,  NULL,        N'ERROR_06'),
-- ---------- Обидва параметри поза діапазоном ----------
(N'Обидва > int.MaxValue',                            2147483648,  2147483648,  NULL,        N'ERROR_06'),
(N'Обидва < int.MinValue',                            -2147483649, -2147483649, NULL,        N'ERROR_06'),
(N'long.MaxValue + long.MinValue',                    9223372036854775807, -9223372036854775807-1, NULL, N'ERROR_06');
GO

SELECT * FROM dbo.AddTestCases ORDER BY Id;
GO
