\set ON_ERROR_STOP on
BEGIN;
DO $$
BEGIN
    IF current_database() <> 'equipment_borrowing_lab5_test' THEN
        RAISE EXCEPTION 'This fault seam requires equipment_borrowing_lab5_test.';
    END IF;
END;
$$;
CREATE SEQUENCE lab5_rollback_witness;
CREATE FUNCTION lab5_fail_second_insert() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF NEW."Status" = 0 AND EXISTS (
        SELECT 1 FROM "Students" WHERE "Id"=NEW."StudentId" AND "StudentNumber"='ST-400'
    ) AND EXISTS (
        SELECT 1 FROM "Borrowings" WHERE "StudentId"=NEW."StudentId" AND "Status"=0
    ) THEN
        PERFORM nextval('lab5_rollback_witness');
        RAISE EXCEPTION 'Controlled T05 failure after the first insert';
    END IF;
    RETURN NEW;
END;
$$;
CREATE TRIGGER lab5_fail_second_insert BEFORE INSERT ON "Borrowings"
FOR EACH ROW EXECUTE FUNCTION lab5_fail_second_insert();
COMMIT;
