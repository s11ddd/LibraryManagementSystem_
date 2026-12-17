-- Option 2. Run once on an EMPTY librarymanagementsystem schema in MySQL 8.0.45.
-- Stop on any error. Do not run the original schema.sql or seed.sql with this script.
USE librarymanagementsystem;
SET default_storage_engine=InnoDB;

CREATE TABLE MemberType (
 member_type_id INT AUTO_INCREMENT PRIMARY KEY, type_name VARCHAR(40) NOT NULL UNIQUE,
 max_loans INT NOT NULL, loan_days INT NOT NULL, max_renewals INT NOT NULL,
 pickup_days INT NOT NULL DEFAULT 1 CHECK(pickup_days BETWEEN 1 AND 3650),
 can_reserve BOOLEAN NOT NULL, daily_fine DECIMAL(12,2) NOT NULL,
 fine_cap DECIMAL(12,2) NOT NULL, allowed_balance DECIMAL(12,2) NOT NULL,
 CHECK(max_loans>=0 AND loan_days>0 AND max_renewals>=0 AND daily_fine>=0 AND fine_cap>=0 AND allowed_balance>=0)
);
CREATE TABLE Member (
 member_id INT AUTO_INCREMENT PRIMARY KEY, card_number VARCHAR(30) NOT NULL UNIQUE,
 member_type_id INT NOT NULL, full_name VARCHAR(150) NOT NULL, email VARCHAR(254) NOT NULL,
 phone VARCHAR(40), address VARCHAR(300), registered_on DATE NOT NULL, expires_on DATE NOT NULL,
 status VARCHAR(16) NOT NULL, FOREIGN KEY(member_type_id) REFERENCES MemberType(member_type_id),
 CHECK(expires_on>=registered_on)
);
CREATE TABLE UserAccount (
 account_id INT AUTO_INCREMENT PRIMARY KEY, member_id INT UNIQUE,
 um_id VARCHAR(30) UNIQUE,
 login_email VARCHAR(254) NOT NULL UNIQUE, display_name VARCHAR(150) NOT NULL,
 password_hash VARCHAR(255) NOT NULL, role ENUM('Librarian','Library Staff','Library Member') NOT NULL,
 enabled BOOLEAN NOT NULL, must_change BOOLEAN NOT NULL DEFAULT FALSE,
 FOREIGN KEY(member_id) REFERENCES Member(member_id), CHECK((role='Library Member')=(member_id IS NOT NULL))
);
CREATE TABLE NotificationRead (
 account_id INT NOT NULL, notification_key VARCHAR(255) COLLATE utf8mb4_bin NOT NULL,
 read_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
 PRIMARY KEY(account_id,notification_key),
 FOREIGN KEY(account_id) REFERENCES UserAccount(account_id)
);
CREATE TABLE Publisher (publisher_id INT AUTO_INCREMENT PRIMARY KEY, name VARCHAR(160) NOT NULL UNIQUE);
CREATE TABLE Category (category_id INT AUTO_INCREMENT PRIMARY KEY, name VARCHAR(100) NOT NULL UNIQUE);
CREATE TABLE Contributor (contributor_id INT AUTO_INCREMENT PRIMARY KEY, display_name VARCHAR(160) NOT NULL UNIQUE);
CREATE TABLE Title (
 title_id INT AUTO_INCREMENT PRIMARY KEY, title VARCHAR(250) NOT NULL, subtitle VARCHAR(250),
 isbn VARCHAR(17) UNIQUE, call_number VARCHAR(60), publisher_id INT, category_id INT NOT NULL,
 published_year SMALLINT, edition VARCHAR(60), language VARCHAR(60), page_count INT,
 description VARCHAR(1000), resource_type VARCHAR(32) NOT NULL, reference_only BOOLEAN NOT NULL,
 cover_uri VARCHAR(500), download_uri VARCHAR(1000), added_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
 archived_at DATETIME, FOREIGN KEY(publisher_id) REFERENCES Publisher(publisher_id),
 FOREIGN KEY(category_id) REFERENCES Category(category_id)
);
CREATE TABLE TitleCredit (
 title_id INT NOT NULL, contributor_id INT NOT NULL, credit_role VARCHAR(12) NOT NULL, credit_order SMALLINT NOT NULL,
 PRIMARY KEY(title_id,contributor_id,credit_role), FOREIGN KEY(title_id) REFERENCES Title(title_id),
 FOREIGN KEY(contributor_id) REFERENCES Contributor(contributor_id)
);
CREATE TABLE BookCopy (
 copy_id INT AUTO_INCREMENT PRIMARY KEY, title_id INT NOT NULL, accession_number VARCHAR(40) NOT NULL UNIQUE,
 shelf VARCHAR(80) NOT NULL, `condition` VARCHAR(16) NOT NULL, acquired_on DATE NOT NULL, withdrawn_at DATETIME, withdrawal_reason VARCHAR(300),
 UNIQUE(copy_id,title_id),
 FOREIGN KEY(title_id) REFERENCES Title(title_id)
);
CREATE TABLE StockCheck (
 check_id INT AUTO_INCREMENT PRIMARY KEY, copy_id INT NOT NULL, verified_by INT NOT NULL,
 verified_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP, observed_shelf VARCHAR(80) NOT NULL, observed_condition VARCHAR(16) NOT NULL,
 FOREIGN KEY(copy_id) REFERENCES BookCopy(copy_id), FOREIGN KEY(verified_by) REFERENCES UserAccount(account_id)
);
CREATE TABLE Loan (
 loan_id INT AUTO_INCREMENT PRIMARY KEY, member_id INT NOT NULL, copy_id INT NOT NULL, issued_by INT NOT NULL,
 checked_out_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP, initial_due_on DATE NOT NULL,
 daily_rate_at_issue DECIMAL(12,2) NOT NULL, fine_cap_at_issue DECIMAL(12,2) NOT NULL,
 returned_at DATETIME, received_by INT, open_copy INT AS (IF(returned_at IS NULL,copy_id,NULL)) STORED UNIQUE,
 UNIQUE(loan_id,member_id),
 FOREIGN KEY(member_id) REFERENCES Member(member_id), FOREIGN KEY(copy_id) REFERENCES BookCopy(copy_id),
 FOREIGN KEY(issued_by) REFERENCES UserAccount(account_id), FOREIGN KEY(received_by) REFERENCES UserAccount(account_id)
);
CREATE TABLE Renewal (
 renewal_id INT AUTO_INCREMENT PRIMARY KEY, loan_id INT NOT NULL, approved_by INT NOT NULL,
 approved_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP, new_due_on DATE NOT NULL,
 FOREIGN KEY(loan_id) REFERENCES Loan(loan_id), FOREIGN KEY(approved_by) REFERENCES UserAccount(account_id)
);
CREATE TABLE Reservation (
 reservation_id INT AUTO_INCREMENT PRIMARY KEY, member_id INT NOT NULL, title_id INT NOT NULL,
 placed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP, status VARCHAR(16) NOT NULL,
 ready_at DATETIME, pickup_deadline DATETIME,
 CHECK((ready_at IS NULL AND pickup_deadline IS NULL) OR
       (ready_at IS NOT NULL AND pickup_deadline IS NOT NULL AND pickup_deadline>ready_at)),
 closed_at DATETIME, assigned_copy_id INT, pending_title INT AS (IF(closed_at IS NULL,title_id,NULL)) STORED,
 UNIQUE(member_id,pending_title), FOREIGN KEY(member_id) REFERENCES Member(member_id),
 FOREIGN KEY(title_id) REFERENCES Title(title_id), FOREIGN KEY(assigned_copy_id,title_id) REFERENCES BookCopy(copy_id,title_id)
);
-- Every charge belongs to a member. A direct charge has no loan.
CREATE TABLE Charge (
 charge_id INT AUTO_INCREMENT PRIMARY KEY, member_id INT NOT NULL, loan_id INT,
 charge_type VARCHAR(24) NOT NULL, assessed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
 amount DECIMAL(12,2) NOT NULL, CHECK(amount>0),
 UNIQUE(charge_id,member_id),
 FOREIGN KEY(member_id) REFERENCES Member(member_id),
 FOREIGN KEY(loan_id,member_id) REFERENCES Loan(loan_id,member_id)
);
-- One cash receipt per transaction. Amount is the amount applied to fines.
CREATE TABLE Payment (
 payment_id INT AUTO_INCREMENT PRIMARY KEY, member_id INT NOT NULL,
 receipt_number VARCHAR(40) NOT NULL UNIQUE, amount DECIMAL(12,2) NOT NULL,
 cash_received DECIMAL(12,2) NOT NULL,
 change_amount DECIMAL(12,2) GENERATED ALWAYS AS (cash_received-amount) STORED,
 method VARCHAR(12) NOT NULL DEFAULT 'Cash',
 received_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP, received_by INT NOT NULL,
 UNIQUE(payment_id,member_id), CHECK(amount>0 AND cash_received>=amount), CHECK(method='Cash'),
 FOREIGN KEY(member_id) REFERENCES Member(member_id),
 FOREIGN KEY(received_by) REFERENCES UserAccount(account_id)
);
-- The shared member_id prevents allocating another member's payment.
-- The future payment service must lock charges and verify the allocation sum
-- equals Payment.amount and no charge is overpaid before committing.
CREATE TABLE PaymentAllocation (
 payment_id INT NOT NULL, charge_id INT NOT NULL, member_id INT NOT NULL,
 amount DECIMAL(12,2) NOT NULL, CHECK(amount>0),
 PRIMARY KEY(payment_id,charge_id),
 FOREIGN KEY(payment_id,member_id) REFERENCES Payment(payment_id,member_id),
 FOREIGN KEY(charge_id,member_id) REFERENCES Charge(charge_id,member_id)
);
CREATE TABLE Adjustment (
 adjustment_id INT AUTO_INCREMENT PRIMARY KEY, charge_id INT NOT NULL, amount_delta DECIMAL(12,2) NOT NULL,
 reason VARCHAR(300) NOT NULL, approved_by INT NOT NULL, approved_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
 FOREIGN KEY(charge_id) REFERENCES Charge(charge_id), FOREIGN KEY(approved_by) REFERENCES UserAccount(account_id)
);
CREATE VIEW LoanDetails AS
 SELECT l.*,m.card_number,m.full_name,c.accession_number,c.title_id,t.title,
 COALESCE((SELECT MAX(new_due_on) FROM Renewal WHERE loan_id=l.loan_id),initial_due_on) due_on,
 (SELECT COUNT(*) FROM Renewal WHERE loan_id=l.loan_id) renewals
 FROM Loan l JOIN Member m USING(member_id) JOIN BookCopy c USING(copy_id) JOIN Title t USING(title_id);
CREATE VIEW Balances AS
 SELECT ch.*,l.accession_number,
 ch.amount-COALESCE((SELECT SUM(amount) FROM PaymentAllocation WHERE charge_id=ch.charge_id),0)
 +COALESCE((SELECT SUM(amount_delta) FROM Adjustment WHERE charge_id=ch.charge_id),0) balance
 FROM Charge ch LEFT JOIN LoanDetails l USING(loan_id);

-- Verification. Expect 18 tables and 2 views.
SELECT DATABASE() AS schema_name, VERSION() AS server_version,
 SUM(TABLE_TYPE='BASE TABLE') AS base_tables, SUM(TABLE_TYPE='VIEW') AS views_created
FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE();
SELECT TABLE_NAME, TABLE_TYPE FROM information_schema.TABLES
WHERE TABLE_SCHEMA=DATABASE() ORDER BY TABLE_TYPE,TABLE_NAME;
