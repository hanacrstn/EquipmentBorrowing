\set ON_ERROR_STOP on
BEGIN;
DO $$
BEGIN
    IF current_database() <> 'equipment_borrowing_lab5_test' THEN
        RAISE EXCEPTION 'This cleanup requires equipment_borrowing_lab5_test.';
    END IF;
END;
$$;
DROP TRIGGER lab5_fail_second_insert ON "Borrowings";
DROP FUNCTION lab5_fail_second_insert();
DROP SEQUENCE lab5_rollback_witness;
COMMIT;
