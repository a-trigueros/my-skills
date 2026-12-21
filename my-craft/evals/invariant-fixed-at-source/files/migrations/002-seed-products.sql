-- Migration 002 : données réelles. L'importateur bogué de 2024 a laissé
-- des prix négatifs, et d'anciens jobs en écrivent encore.
INSERT INTO Products (Sku, Price) VALUES
    ('CHAIR-01', 89.90),
    ('DESK-014', -199.00),
    ('LAMP-077', 34.50),
    ('SHELF-02', -12.75);
