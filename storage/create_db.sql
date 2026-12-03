CREATE TABLE Categories (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE
);

CREATE TABLE Products (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Code TEXT NOT NULL UNIQUE,
    Name TEXT NOT NULL,
    Brand TEXT NOT NULL,
    Price REAL NOT NULL CHECK(Price >= 0),
    Quantity INTEGER NOT NULL CHECK(Quantity >= 0),
    CategoryId INTEGER NOT NULL,
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE RESTRICT
);

CREATE VIEW v_ProductDetails AS
SELECT
    p.Id,
    p.Code,
    p.Name,
    p.Brand,
    c.Name AS Category,
    p.Price,
    p.Quantity
FROM Products p
INNER JOIN Categories c ON p.CategoryId = c.Id;

CREATE VIEW v_CategorySummary AS
SELECT
    c.Name AS Category,
    COUNT(p.Id) AS ItemsCount,
    COALESCE(SUM(p.Quantity), 0) AS TotalQuantity,
    COALESCE(SUM(p.Price * p.Quantity), 0) AS TotalValue
FROM Categories c
LEFT JOIN Products p ON p.CategoryId = c.Id
GROUP BY c.Id, c.Name;

INSERT INTO Categories (Id, Name) 
VALUES (1, 'Процессоры'),
       (2, 'Видеокарты'),
       (3, 'Накопители SSD'),
       (4, 'Оперативная память'),
       (5, 'Мониторы');

INSERT INTO Products (Code, Name, Brand, Price, Quantity, CategoryId) 
VALUES ('CPU-101', 'Ryzen 5 7500F', 'AMD', 13399.00, 14, 1),
       ('CPU-102', 'Core i5-14400F', 'Intel', 14499.00, 9, 1),
       ('GPU-201', 'RTX 4060 8GB', 'Palit', 30499.00, 7, 2),
       ('GPU-202', 'RX 7700 XT 12GB', 'Sapphire', 46799.00, 4, 2),
       ('SSD-301', 'Samsung 980 PRO 1TB', 'Samsung', 25699.00, 22, 3),
       ('SSD-302', 'Kingston KC3000 2TB', 'Kingston', 25199.00, 11, 3),
       ('RAM-401', 'DDR5 32GB (2x16)', 'G.Skill', 63799.00, 18, 4),
       ('RAM-402', 'DDR4 16GB (2x8)', 'Corsair', 25000.00, 25, 4),
       ('MON-501', 'Монитор 27" IPS 165Hz', 'LG', 104999.00, 6, 5),
       ('MON-502', 'Монитор 27" VA 165Hz', 'Samsung', 16999.00, 8, 5);