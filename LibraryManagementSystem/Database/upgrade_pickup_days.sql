-- Run once as the database administrator on an older v2 database.
USE librarymanagementsystem;
ALTER TABLE MemberType ADD COLUMN pickup_days INT NOT NULL DEFAULT 1
    CHECK (pickup_days BETWEEN 1 AND 3650);
