-- Migration 002 : droits de base de l'application.
INSERT INTO Droits (Code, Label) VALUES
    ('lecture', 'Consulter les documents'),
    ('ecriture', 'Modifier les documents');
