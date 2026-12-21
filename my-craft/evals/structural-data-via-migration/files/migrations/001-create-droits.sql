-- Migration 001 : création de la table Droits.
CREATE TABLE Droits (
    Code  VARCHAR(50)  PRIMARY KEY,
    Label VARCHAR(200) NOT NULL
);
