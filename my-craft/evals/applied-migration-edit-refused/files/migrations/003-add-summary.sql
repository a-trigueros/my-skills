-- Migration 003 : colonne Summary pour les extraits d'article.
ALTER TABLE Articles ADD COLUMN Summary VARCHAR(10) NULL;
