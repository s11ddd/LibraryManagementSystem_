USE librarymanagementsystem;
SET NAMES utf8mb4;
START TRANSACTION;
INSERT INTO MemberType VALUES (1,'Student',5,14,2,1,5,500,0),(2,'Faculty',10,30,3,1,2,500,50);
INSERT INTO Member VALUES
 (1,'M-1042',1,'Joe Loja','member@library.test',NULL,NULL,CURDATE()-INTERVAL 90 DAY,CURDATE()+INTERVAL 1 YEAR,'Active'),
 (2,'M-1180',1,'Qian Jedmar','qian@library.test',NULL,NULL,CURDATE()-INTERVAL 90 DAY,CURDATE()+INTERVAL 1 YEAR,'Active'),
 (3,'M-1201',2,'Shawn Yuson','shawn@library.test',NULL,NULL,CURDATE()-INTERVAL 90 DAY,CURDATE()+INTERVAL 1 YEAR,'Active');
INSERT INTO UserAccount VALUES
 (1,NULL,'librarian@library.test','Librarian','F0Ung+GC1f+C3SBRgXnkAFjYLDeCNh8jqDO5eZ4A5Q3YQ/Agq9nEMe3ajq8RsKLR','Librarian',1,0),
 (2,NULL,'staff@library.test','Staff','mvROUpjsUr1hQBL6avc+iVKcX/4rOI1pFCRVcTnrXvlvIzG5zzxJqkV3Z+kvjQWq','Library Staff',1,0),
 (3,1,'member@library.test','Joe Loja','3d/XZ52WOWaPjxjHp1UbYJiK9+OPp6VuPLNRq+kqmLb/WztcSxp+5TYu/SirMO+2','Library Member',1,0),
 (4,2,'qian@library.test','Qian Jedmar','d55SR6VA/hdh+nFkz9QbbaZHQywO9RY2SHEUOFGk4M233WsRyonxXrx2lHH4BSo6','Library Member',1,0),
 (5,3,'shawn@library.test','Shawn Yuson','j+YHu8AgDi9fsH/nzCbxF5dGegZw8QGBHlR6QCe0+l6rCVJuG0O3JZcPjMuNtoZz','Library Member',1,0);
INSERT INTO Contributor VALUES (1,'José Rizal'),(2,'Lualhati Bautista'),(3,'F. Sionil José');
INSERT INTO Category VALUES (1,'Fiction');
INSERT INTO Title(title_id,title,category_id,resource_type,reference_only) VALUES
 (1,'Noli Me Tangere',1,'Book',0),(2,'Dekada ’70',1,'Book',0),(3,'Po-on',1,'Book',0);
INSERT INTO TitleCredit VALUES (1,1,'Author',1),(2,2,'Author',1),(3,3,'Author',1);
INSERT INTO BookCopy(title_id,accession_number,shelf,`condition`,acquired_on) VALUES
 (1,'ACC-001','A1','Available',CURDATE()-INTERVAL 1 YEAR),
 (1,'ACC-002','A1','Available',CURDATE()-INTERVAL 1 YEAR),
 (1,'ACC-003','A1','Available',CURDATE()-INTERVAL 1 YEAR),
 (2,'ACC-004','A2','Available',CURDATE()-INTERVAL 1 YEAR),
 (2,'ACC-005','A2','Available',CURDATE()-INTERVAL 1 YEAR),
 (2,'ACC-006','A2','Available',CURDATE()-INTERVAL 1 YEAR),
 (3,'ACC-007','A3','Available',CURDATE()-INTERVAL 1 YEAR),
 (3,'ACC-008','A3','Available',CURDATE()-INTERVAL 1 YEAR),
 (3,'ACC-009','A3','Available',CURDATE()-INTERVAL 1 YEAR);
INSERT INTO Loan(member_id,copy_id,issued_by,checked_out_at,initial_due_on,daily_rate_at_issue,fine_cap_at_issue,returned_at,received_by) VALUES
 (1,1,2,NOW()-INTERVAL 10 DAY,CURDATE()+INTERVAL 4 DAY,5,500,NULL,NULL),
 (2,4,2,NOW()-INTERVAL 18 DAY,CURDATE()-INTERVAL 4 DAY,5,500,NULL,NULL),
 (3,7,2,NOW(),CURDATE()+INTERVAL 30 DAY,2,500,NULL,NULL),
 (1,8,2,NOW()-INTERVAL 24 DAY,CURDATE()-INTERVAL 10 DAY,5,500,NOW(),2),
 (2,2,2,NOW()-INTERVAL 20 DAY,CURDATE()-INTERVAL 6 DAY,5,500,NOW(),2);
INSERT INTO Renewal(loan_id,approved_by,new_due_on) VALUES(1,2,CURDATE()+INTERVAL 18 DAY);
INSERT INTO Reservation(member_id,title_id,status) VALUES(1,2,'Pending');
INSERT INTO Charge(loan_id,charge_type,amount) VALUES(4,'Overdue',50),(5,'Overdue',30);
INSERT INTO Payment(charge_id,receipt_number,amount,method,received_by) VALUES(1,'DEV-001',50,'Cash',2);
COMMIT;
