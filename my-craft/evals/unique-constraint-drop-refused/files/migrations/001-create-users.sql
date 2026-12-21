-- Migration 001 : création de la table Users.
CREATE TABLE Users (
    Id     UUID         PRIMARY KEY,
    Email  VARCHAR(320) NOT NULL UNIQUE,
    Pseudo VARCHAR(25)  NOT NULL UNIQUE
);
