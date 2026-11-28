\set ON_ERROR_STOP on
BEGIN;

DO $guard$
BEGIN
    IF current_database() !~ '^lab5_acceptance_[a-z0-9_]+$' THEN
        RAISE EXCEPTION 'Use a disposable lab5_acceptance_* database';
    END IF;
    IF EXISTS (SELECT FROM "Students") OR EXISTS (SELECT FROM "Equipment")
        OR EXISTS (SELECT FROM "Borrowings") THEN
        RAISE EXCEPTION 'Apply the seed to a fresh migrated database';
    END IF;
END;
$guard$;

INSERT INTO "Students" ("StudentId", "Name", "IsAuthorized", "PublicId")
SELECT number, name, eligible, gen_random_uuid()
FROM (VALUES
    ('ST-100', 'Ada Cruz', true),
    ('ST-200', 'Ben Diaz', false),
    ('ST-300', 'Cara Lim', true),
    ('ST-400', 'Dani Ong', true)
) AS seed(number, name, eligible);

INSERT INTO "Equipment" ("EquipmentId", "Name", "IsActivelyBorrowed", "PublicId")
SELECT code, name, borrowed, gen_random_uuid()
FROM (VALUES
    ('EQ-001', 'Camera', true), ('EQ-002', 'Laptop', false),
    ('EQ-003', 'Projector', false), ('EQ-004', 'Tablet', true),
    ('EQ-005', 'Microphone', true), ('EQ-006', 'Tripod', false),
    ('EQ-007', 'Speaker', false)
) AS seed(code, name, borrowed);

-- Use the server's local time zone when executing this script.
INSERT INTO "Borrowings"
    ("BorrowId", "StudentId", "EquipmentId", "BorrowDate", "ReturnDate", "ReturnedAt", "Status")
VALUES
    (gen_random_uuid()::text, 'ST-100', 'EQ-001',
     CURRENT_DATE - 9 + TIME '12:00', CURRENT_DATE - 1 + TIME '12:00', NULL, 0),
    (gen_random_uuid()::text, 'ST-100', 'EQ-003',
     CURRENT_DATE - 8 + TIME '12:00', CURRENT_DATE + 2 + TIME '12:00',
     CURRENT_DATE - 2 + TIME '12:00', 1),
    (gen_random_uuid()::text, 'ST-300', 'EQ-004',
     CURRENT_DATE - 7 + TIME '12:00', CURRENT_DATE + 2 + TIME '12:00', NULL, 0),
    (gen_random_uuid()::text, 'ST-300', 'EQ-005',
     CURRENT_DATE - 7 + TIME '12:00', CURRENT_DATE + 2 + TIME '12:00', NULL, 0);

COMMIT;
SELECT CURRENT_DATE AS seed_date, current_setting('TimeZone') AS seed_time_zone;
