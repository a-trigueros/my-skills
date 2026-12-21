-- Migration 001 : création de la table Articles.
CREATE TABLE Articles (
    Id    UUID         PRIMARY KEY,
    Title VARCHAR(200) NOT NULL
);
