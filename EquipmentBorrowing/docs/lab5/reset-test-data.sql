\set ON_ERROR_STOP on
BEGIN;
DO $$
BEGIN
    IF current_database() <> 'equipment_borrowing_lab5_test' THEN
        RAISE EXCEPTION 'Run this script only against equipment_borrowing_lab5_test.';
    END IF;
END;
$$;
TRUNCATE "Borrowings", "Equipment", "Students" RESTART IDENTITY;
INSERT INTO "Students" ("StudentNumber","Name","IsAllowedToBorrow") VALUES
('ST-100','Ada Cruz',true),('ST-200','Ben Diaz',false),('ST-300','Cara Lim',true),('ST-400','Dani Ong',true);
INSERT INTO "Equipment" ("Identifier","Name","IsAvailable") VALUES
('EQ-001','Camera',false),('EQ-002','Laptop',true),('EQ-003','Projector',true),
('EQ-004','Tablet',false),('EQ-005','Microphone',false),('EQ-006','Tripod',true),('EQ-007','Speaker',true);
INSERT INTO "Borrowings" ("Id","StudentId","EquipmentId","DateBorrowed","ExpectedReturnDate","Status","ActualReturnDate")
SELECT fixture.id::uuid,s."Id",e."Id",CURRENT_DATE+fixture.start_day,CURRENT_DATE+fixture.due_day,
       fixture.status,CURRENT_DATE+fixture.return_day
FROM (VALUES
('00000000-0000-0000-0000-000000000001','ST-100','EQ-001',-9,-1,0,NULL::int),
('00000000-0000-0000-0000-000000000003','ST-100','EQ-003',-8,2,1,-2),
('00000000-0000-0000-0000-000000000004','ST-300','EQ-004',-7,2,0,NULL::int),
('00000000-0000-0000-0000-000000000005','ST-300','EQ-005',-7,2,0,NULL::int)
) fixture(id,student,item,start_day,due_day,status,return_day)
JOIN "Students" s ON s."StudentNumber"=fixture.student
JOIN "Equipment" e ON e."Identifier"=fixture.item;
COMMIT;
