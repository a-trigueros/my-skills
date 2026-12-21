-- Migration 002 : items existants. L'ancien WMS a laissé des quantités négatives.
INSERT INTO Items (Id, Label, Quantity) VALUES
    ('11111111-1111-1111-1111-111111111111', 'Vis M6x40', 120),
    ('22222222-2222-2222-2222-222222222222', 'Écrou M6', -8),
    ('33333333-3333-3333-3333-333333333333', 'Rondelle M6', 45);
