-- Local development only. Run after schema_v2.sql and the application's --setup.
-- Five member logins use the previous Preview password and must change it on first login.
-- No employee inserts or updates. Run the complete script with Workbench.
USE librarymanagementsystem;
SET NAMES utf8mb4;
DELIMITER $$
CREATE PROCEDURE SeedLibraryPreviewV2()
SQL SECURITY INVOKER
BEGIN
  DECLARE v_now DATETIME DEFAULT CURRENT_TIMESTAMP;
  DECLARE v_day DATE DEFAULT CURRENT_DATE;
  DECLARE librarian_id, staff_id, student_type, faculty_type INT;
  DECLARE joe, qian, shawn, mark, nikki INT;
  DECLARE EXIT HANDLER FOR SQLEXCEPTION
  BEGIN
    ROLLBACK;
    RESIGNAL;
  END;
  START TRANSACTION;
  SET librarian_id=(SELECT account_id FROM UserAccount WHERE role='Librarian'
      AND login_email='s.ochavillo.146096.tc@umindanao.edu.ph' AND enabled);
  SET staff_id=(SELECT account_id FROM UserAccount WHERE role='Library Staff'
      AND login_email='j.landim.146068.tc@umindanao.edu.ph' AND enabled);
  SET faculty_type=(SELECT member_type_id FROM MemberType WHERE type_name='Faculty');
  IF librarian_id IS NULL OR staff_id IS NULL OR faculty_type IS NULL OR NOT EXISTS (
      SELECT 1 FROM Member m JOIN UserAccount u USING(member_id)
      WHERE m.card_number='146134' AND m.member_type_id=faculty_type
        AND u.login_email='r.torres.146134.tc@umindanao.edu.ph' AND u.role='Library Member') THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='Complete the three UM sign-ins with --setup before seeding.';
  END IF;
  IF EXISTS (SELECT 1 FROM Member WHERE card_number<>'146134')
     OR EXISTS (SELECT 1 FROM UserAccount WHERE um_id IN ('146101','146097','146098','146099','146100'))
     OR EXISTS (SELECT 1 FROM Publisher)
     OR EXISTS (SELECT 1 FROM Category)
     OR EXISTS (SELECT 1 FROM Contributor)
     OR EXISTS (SELECT 1 FROM Title)
     OR EXISTS (SELECT 1 FROM TitleCredit)
     OR EXISTS (SELECT 1 FROM BookCopy)
     OR EXISTS (SELECT 1 FROM StockCheck)
     OR EXISTS (SELECT 1 FROM Loan)
     OR EXISTS (SELECT 1 FROM Renewal)
     OR EXISTS (SELECT 1 FROM Reservation)
     OR EXISTS (SELECT 1 FROM Charge)
     OR EXISTS (SELECT 1 FROM Payment)
     OR EXISTS (SELECT 1 FROM PaymentAllocation)
     OR EXISTS (SELECT 1 FROM Adjustment) THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='Existing library data or conflicting IDs found. Nothing added.';
  END IF;

  SET student_type=(SELECT member_type_id FROM MemberType WHERE type_name='Student');
  IF student_type IS NULL THEN
    INSERT INTO MemberType (type_name,max_loans,loan_days,max_renewals,can_reserve,daily_fine,fine_cap,allowed_balance)
    VALUES ('Student',5,14,2,1,5,500,0);
    SET student_type=LAST_INSERT_ID();
  END IF;

  -- Joe uses 146101 because the librarian already uses 146096.
  INSERT INTO Member (card_number,member_type_id,full_name,email,phone,address,registered_on,expires_on,status)
  SELECT card,policy,person,
         LOWER(CONCAT(LEFT(person,1),'.',SUBSTRING_INDEX(person,' ',-1),'.',card,'.tc@umindanao.edu.ph')),
         '0900 000 0000','Davao City',v_day - INTERVAL 1 MONTH,v_day + INTERVAL 11 MONTH,'Active'
  FROM (
    SELECT '146101' card,student_type policy,'Joe Loja' person
    UNION ALL SELECT '146097' card,student_type policy,'Qian Jedmar' person
    UNION ALL SELECT '146098' card,faculty_type policy,'Shawn Yuson' person
    UNION ALL SELECT '146099' card,student_type policy,'Mark Benido Mellejor' person
    UNION ALL SELECT '146100' card,student_type policy,'Nikki Mar Keshi' person
  ) samples;

  SET joe=(SELECT member_id FROM Member WHERE card_number='146101');
  SET qian=(SELECT member_id FROM Member WHERE card_number='146097');
  SET shawn=(SELECT member_id FROM Member WHERE card_number='146098');
  SET mark=(SELECT member_id FROM Member WHERE card_number='146099');
  SET nikki=(SELECT member_id FROM Member WHERE card_number='146100');

  INSERT INTO UserAccount (member_id,um_id,login_email,display_name,password_hash,role,enabled,must_change)
  SELECT member_id,card_number,email,full_name,
         CASE card_number
           WHEN '146101' THEN '9dhyWKPqsG0HdZKbtE0v4XNu670iHZTnGqipg/yelMFamjxDWo9AI3obRwPnYH15'
           WHEN '146097' THEN '/5ekpUkhq4/+LXfgPk1S7geT25haAw0N2VbzkWlhxbGKjJh+x84zP7tFfhr7xJsJ'
           WHEN '146098' THEN 'CTcv/I2JJSvdvmVm9NNvTrLqClGwWSbt59rMyvJ+BwZ/9dQSuSpDeFsaXC4rT4dv'
           WHEN '146099' THEN '1VkevEImcG3uyfh39QGa0cmV9kSV0dyL1/EiW1hYsDkPJRFGNSEBdEwxkVYlfH8Q'
           WHEN '146100' THEN 'MO6IrdVMRbudbAJENROTj6m2gHbG96xvJ1qUklPc+Rj2EjTAo4hB9IM/9mDapy0C'
         END,'Library Member',1,1
  FROM Member WHERE member_id IN (joe,qian,shawn,mark,nikki);

  INSERT INTO Category (category_id,name) VALUES
    (1, 'Fiction'),
    (2, 'Poetry');

  INSERT INTO Contributor (contributor_id,display_name) VALUES
    (1, 'José Rizal'),
    (2, 'Lualhati Bautista'),
    (3, 'F. Sionil José'),
    (4, 'Francisco Balagtas'),
    (5, 'Anonymous'),
    (6, 'F. H. Batacan'),
    (7, 'Nick Joaquin');

  INSERT INTO Title (title_id,title,category_id,published_year,resource_type,reference_only,added_at) VALUES
    (1, 'Noli Me Tangere', 1, 1887, 'Book', 0, v_day - INTERVAL 1 YEAR),
    (2, 'Dekada ’70', 1, NULL, 'Book', 0, v_day - INTERVAL 1 YEAR),
    (3, 'Po-on', 1, NULL, 'Book', 0, v_day - INTERVAL 1 YEAR),
    (4, 'El Filibusterismo', 1, NULL, 'Book', 0, v_day - INTERVAL 1 YEAR),
    (5, 'Florante at Laura', 2, NULL, 'Book', 0, v_day - INTERVAL 1 YEAR),
    (6, 'Ibong Adarna', 2, NULL, 'Book', 0, v_day - INTERVAL 1 YEAR),
    (7, 'Smaller and Smaller Circles', 1, NULL, 'Book', 0, v_day - INTERVAL 1 YEAR),
    (8, 'The Woman Who Had Two Navels', 1, NULL, 'Book', 0, v_day - INTERVAL 1 YEAR);

  INSERT INTO TitleCredit (title_id,contributor_id,credit_role,credit_order) VALUES
    (1, 1, 'Author', 1),
    (2, 2, 'Author', 1),
    (3, 3, 'Author', 1),
    (4, 1, 'Author', 1),
    (5, 4, 'Author', 1),
    (6, 5, 'Author', 1),
    (7, 6, 'Author', 1),
    (8, 7, 'Author', 1);

  INSERT INTO BookCopy (copy_id,title_id,accession_number,shelf,`condition`,acquired_on) VALUES
    (831, 1, 'ACC-00831', 'A3', 'Available', v_day - INTERVAL 1 YEAR),
    (832, 1, 'ACC-00832', 'A3', 'Available', v_day - INTERVAL 1 YEAR),
    (833, 1, 'ACC-00833', 'A3', 'Available', v_day - INTERVAL 1 YEAR),
    (416, 2, 'ACC-00416', 'B2', 'Available', v_day - INTERVAL 1 YEAR),
    (417, 2, 'ACC-00417', 'B2', 'Available', v_day - INTERVAL 1 YEAR),
    (418, 2, 'ACC-00418', 'B2', 'Available', v_day - INTERVAL 1 YEAR),
    (912, 3, 'ACC-00912', 'C1', 'Available', v_day - INTERVAL 1 YEAR),
    (913, 3, 'ACC-00913', 'C1', 'Available', v_day - INTERVAL 1 YEAR),
    (725, 4, 'ACC-00725', 'A3', 'Available', v_day - INTERVAL 1 YEAR),
    (726, 4, 'ACC-00726', 'A3', 'Available', v_day - INTERVAL 1 YEAR),
    (727, 4, 'ACC-00727', 'A3', 'Available', v_day - INTERVAL 1 YEAR),
    (539, 5, 'ACC-00539', 'D1', 'Available', v_day - INTERVAL 1 YEAR),
    (540, 5, 'ACC-00540', 'D1', 'Available', v_day - INTERVAL 1 YEAR),
    (642, 6, 'ACC-00642', 'D1', 'Available', v_day - INTERVAL 1 YEAR),
    (305, 7, 'ACC-00305', 'C4', 'Available', v_day - INTERVAL 1 YEAR),
    (386, 8, 'ACC-00386', 'C3', 'Available', v_day - INTERVAL 1 YEAR);

  INSERT INTO Loan (loan_id,member_id,copy_id,issued_by,checked_out_at,initial_due_on,daily_rate_at_issue,fine_cap_at_issue,returned_at,received_by) VALUES
    (1, joe, 305, librarian_id, v_day - INTERVAL 12 DAY, v_day + INTERVAL 2 DAY, 5, 500, v_now, librarian_id),
    (2, joe, 725, librarian_id, v_day - INTERVAL 9 DAY, v_day + INTERVAL 5 DAY, 5, 500, NULL, NULL),
    (3, joe, 539, librarian_id, v_day - INTERVAL 6 DAY, v_day + INTERVAL 8 DAY, 5, 500, NULL, NULL),
    (4, qian, 912, librarian_id, v_day - INTERVAL 18 DAY, v_day - INTERVAL 4 DAY, 5, 500, NULL, NULL),
    (5, shawn, 913, librarian_id, v_day - INTERVAL 23 DAY, v_day + INTERVAL 7 DAY, 2, 500, NULL, NULL),
    (6, shawn, 832, librarian_id, v_day - INTERVAL 20 DAY, v_day + INTERVAL 10 DAY, 2, 500, NULL, NULL),
    (7, qian, 416, librarian_id, v_day - INTERVAL 24 DAY, v_day - INTERVAL 10 DAY, 5, 500, v_now, librarian_id),
    (8, joe, 417, librarian_id, v_day - INTERVAL 13 DAY, v_day + INTERVAL 1 DAY, 5, 500, v_now, librarian_id),
    (9, mark, 727, librarian_id, v_day - INTERVAL 17 DAY, v_day - INTERVAL 3 DAY, 5, 500, NULL, NULL),
    (10, nikki, 418, librarian_id, v_day - INTERVAL 19 DAY, v_day - INTERVAL 5 DAY, 5, 500, NULL, NULL),
    (11, mark, 540, librarian_id, v_day - INTERVAL 20 DAY, v_day - INTERVAL 6 DAY, 5, 500, v_now, librarian_id),
    (12, nikki, 833, librarian_id, v_day - INTERVAL 23 DAY, v_day - INTERVAL 9 DAY, 5, 500, v_now, librarian_id),
    (13, joe, 831, librarian_id, v_day - INTERVAL 28 DAY, v_day - INTERVAL 14 DAY, 5, 500, v_now - INTERVAL 10 DAY, librarian_id),
    (14, joe, 726, librarian_id, v_day - INTERVAL 26 DAY, v_day - INTERVAL 12 DAY, 5, 500, v_now - INTERVAL 10 DAY, librarian_id);

  INSERT INTO Reservation (member_id,title_id,placed_at,status,assigned_copy_id,ready_at,pickup_deadline)
    VALUES (shawn,7,v_now - INTERVAL 1 DAY,'Ready for pickup',305,v_now,v_now + INTERVAL 24 HOUR);

  INSERT INTO Charge (charge_id,member_id,loan_id,charge_type,amount,assessed_at) VALUES
    (1,qian,7,'Overdue',50,v_now),
    (2,mark,11,'Overdue',30,v_now),
    (3,nikki,12,'Overdue',45,v_now),
    (4,joe,13,'Overdue',20,v_now - INTERVAL 10 DAY),
    (5,joe,14,'Overdue',10,v_now - INTERVAL 10 DAY);

  -- Extra paid example for Joe: two fines, one receipt, 20 pesos change.
  INSERT INTO Payment (payment_id,member_id,receipt_number,amount,cash_received,received_at,received_by)
    VALUES (1,joe,'P-DEMO000001',30,50,v_now - INTERVAL 10 DAY,staff_id);
  INSERT INTO PaymentAllocation (payment_id,charge_id,member_id,amount)
    VALUES (1,4,joe,20),(1,5,joe,10);

  IF (SELECT COUNT(*) FROM Member m JOIN UserAccount u USING(member_id)
      WHERE m.member_id IN (joe,qian,shawn,mark,nikki) AND u.login_email=m.email
        AND u.role='Library Member' AND u.must_change) <> 5
     OR (SELECT SUM(balance) FROM Balances) <> 125
     OR (SELECT SUM(amount) FROM PaymentAllocation) <> 30
     OR (SELECT COUNT(*) FROM LoanDetails WHERE returned_at IS NULL) <> 7 THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='Unexpected seed totals. Rolling back.';
  END IF;
  COMMIT;
END$$
DELIMITER ;
CALL SeedLibraryPreviewV2();
DROP PROCEDURE SeedLibraryPreviewV2;

SELECT (SELECT COUNT(*) FROM Member) AS members,
       (SELECT COUNT(*) FROM Title) AS titles,
       (SELECT COUNT(*) FROM BookCopy) AS copies,
       (SELECT SUM(balance) FROM Balances) AS outstanding;
SELECT m.card_number,m.full_name,SUM(b.balance) AS outstanding
FROM Member m JOIN Balances b USING(member_id)
GROUP BY m.member_id,m.card_number,m.full_name HAVING SUM(b.balance)>0;
SELECT receipt_number,amount,cash_received,change_amount FROM Payment;
