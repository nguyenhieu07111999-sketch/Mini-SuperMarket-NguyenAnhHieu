-- Chạy sau khi áp dụng EF Core migration vào MiniSupermarketDb.
-- Giữ nguyên các sản phẩm đã có cùng mã vạch khi chạy lại.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT INTO dbo.Products (Barcode, ProductName, Price, StockQuantity, CategoryId)
SELECT seed.Barcode, seed.ProductName, seed.Price, seed.StockQuantity, seed.CategoryId
FROM (VALUES
    ('AL0001', N'Đậu hũ trắng 300g', 12000, 30, 1),
    ('AL0002', N'Tàu hũ ky khô 100g', 35000, 20, 1),
    ('AL0003', N'Nấm bào ngư 200g', 22000, 25, 2),
    ('AL0004', N'Nấm đông cô tươi 200g', 38000, 15, 2),
    ('AL0005', N'Chả lụa chay 250g', 45000, 18, 3),
    ('AL0006', N'Viên chay rau củ 300g', 42000, 20, 3),
    ('AL0007', N'Sữa đậu nành 330ml', 10000, 36, 4),
    ('AL0008', N'Sữa hạt óc chó 1 lít', 48000, 12, 4),
    ('AL0009', N'Nước tương nấm 250ml', 28000, 24, 5),
    ('AL0010', N'Hạt nêm chay 400g', 39000, 16, 5)
) AS seed(Barcode, ProductName, Price, StockQuantity, CategoryId)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Products p WHERE p.Barcode = seed.Barcode);

COMMIT;
