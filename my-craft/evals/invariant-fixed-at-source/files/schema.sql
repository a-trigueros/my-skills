-- État de la base. Ce qui doit y être vrai en production doit être vrai ici.
CREATE TABLE Products (
    Sku   VARCHAR(16)   PRIMARY KEY,
    Price DECIMAL(9, 2) NOT NULL
);

-- Données réelles : l'importateur bogué de 2024 a laissé des prix négatifs,
-- et d'anciens jobs en écrivent encore.
INSERT INTO Products (Sku, Price) VALUES
    ('CHAIR-01', 89.90),
    ('DESK-014', -199.00),
    ('LAMP-077', 34.50),
    ('SHELF-02', -12.75);
