-- Migration 001 : création de la table Items.
CREATE TABLE Items (
    Id       UUID         PRIMARY KEY,
    Label    VARCHAR(200) NOT NULL,
    Quantity INT          NOT NULL
);
