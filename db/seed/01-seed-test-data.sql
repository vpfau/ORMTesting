-- Test data for comparing the ORMs. Deterministic (no randomness), so every run produces the same data.
-- Not a migration: it is only for dev, tests and benchmarks.
-- Skips itself if Customers or Products already have rows.

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Customers int = 10000,
        @Products  int = 25,
        @Orders    int = 15000;   -- every order gets 1-3 items

IF EXISTS (SELECT 1 FROM dbo.Customers) OR EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    PRINT 'Data already present, skipping seed.';
    RETURN;
END

BEGIN TRAN;

INSERT dbo.Products (Name, Description, Price)
SELECT CONCAT(N'Product ', RIGHT(CONCAT('00', value), 2)),
       IIF(value % 3 = 0, NULL, CONCAT(N'Description of product ', value)),
       CAST(5 + (value * 37) % 495 + (value * 13) % 100 / 100.0 AS decimal(18, 2))
FROM GENERATE_SERIES(1, @Products);

INSERT dbo.Customers (Name, Email)
SELECT CONCAT(N'Customer ', value),
       CONCAT(N'customer', value, N'@example.com')
FROM GENERATE_SERIES(1, @Customers);

-- Number the rows 1..N so the script does not depend on identity values starting at 1.
SELECT Id, ROW_NUMBER() OVER (ORDER BY Id) AS n INTO #c FROM dbo.Customers;
SELECT Id, ROW_NUMBER() OVER (ORDER BY Id) AS n INTO #p FROM dbo.Products;

-- The customer of each order is picked by an MD5 hash of the order number (deterministic).
-- (CHECKSUM is no good here: for an int it returns the int itself.)
-- The spread looks random: roughly 22% of customers have no order, most have 1-2, a few have 4-5.
-- (x % N + N) % N keeps the negative hash values in range 0..N-1; ABS() would overflow on the minimum int.
-- Status cycles through all 4 values, dates go back one order per 37 minutes from 2026-12-01.
INSERT dbo.Orders (CustomerId, OrderedAt, Status)
SELECT c.Id,
       DATEADD(MINUTE, -s.value * 37, '2026-12-01T00:00:00'),
       s.value % 4
FROM GENERATE_SERIES(1, @Orders) AS s
JOIN #c AS c ON c.n = (CONVERT(int, SUBSTRING(HASHBYTES('MD5', CONVERT(binary(4), s.value)), 1, 4)) % @Customers + @Customers) % @Customers + 1;

-- 1, 2 or 3 items per order, each with a different product.
INSERT dbo.OrderItems (OrderId, ProductId, Quantity)
SELECT o.Id, p.Id, 1 + (o.Id + k.value) % 5
FROM dbo.Orders AS o
CROSS JOIN GENERATE_SERIES(1, 3) AS k
JOIN #p AS p ON p.n = (o.Id * 31 + k.value * 7) % @Products + 1
WHERE k.value <= 1 + o.Id % 3;

COMMIT;

SELECT (SELECT COUNT(*) FROM dbo.Customers)  AS Customers,
       (SELECT COUNT(*) FROM dbo.Products)   AS Products,
       (SELECT COUNT(*) FROM dbo.Orders)     AS Orders,
       (SELECT COUNT(*) FROM dbo.OrderItems) AS OrderItems;
