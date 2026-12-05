# Lab 5 acceptance record

All eight instructor scenarios passed in the December 5, 2026 run on Windows, .NET 10 and PostgreSQL 18.6. Tested revision `c0bed58`, branch `lab5-api`. The API ran on loopback. Each scenario started with the four-student, seven-item, four-loan fixture in an isolated copy of `equipment_borrowing_lab5_test`. No shared PostgreSQL service was stopped. The server used its actual local date, December 5, with December 7 as the valid due date.

| Test | Expected and observed result | Result and evidence |
|---|---|---|
| T01 | With the desktop closed, the catalog returned seven items, four available, and all four students. Detail, active-loan and history reads matched the fixture. Empty history returned an empty array, unknown resources and route returned 404, and the wrong method returned 405. OpenAPI exposed the sixteen versioned routes with request, response and error schemas. Fresh SQL snapshots matched. | [Pass](evidence/T01.txt) |
| T02 | Creating ST-500 returned 201 with a readable Location. The edited name and contact survived API restart. Blank and duplicate input returned 400 and 409. Restricting S1 blocked a new loan and preserved the active one. Returning it succeeded while restricted. Permitting S1 allowed checkout again. Repeating eligibility left the database unchanged. | [Pass](evidence/T02.txt) |
| T03 | EQ-008 started available and its edited name survived restart. Editing E1 preserved its unavailable state and active history. Blank name, duplicate code and an attempted availability override returned 400, 409 and 400 with unchanged SQL snapshots. | [Pass](evidence/T03.txt) |
| T04 | S4 borrowed E2. The loan became active and E2 became unavailable. Ineligible student, unavailable item, missing reference and invalid date were rejected without writes. Return changed the same loan to Returned and released E2. Repeat return gave 409. Both changes survived API restart. | [Pass](evidence/T04.txt) |
| T05 | Two-item checkout succeeded. Both single and batch checkout could reach exactly three active loans. Going over three returned 409. Duplicate, short, unavailable, restricted, missing and invalid-date batch requests preserved the database. The second-insert fault returned 500 with witness `1\|t` and identical before/after database state. Removing the fault allowed the same batch to succeed. | [Pass](evidence/T05.txt) |
| T06 | Student and item histories matched the expected subjects, including empty and missing cases. Partial mixed-case searches found the expected student names, numbers and equipment. Status filters, both date fields in both directions, combined criteria, reset, no matches and invalid status behaved as expected. SQL state remained unchanged. | [Pass](evidence/T06.txt) |
| T07 | The API answered independently. The running Avalonia application registered and edited a student and item, issued and returned the item, and loaded both histories. A separate HTTP client renamed the item. Desktop refresh displayed the independent edit and SQL confirmed persistence. | [Pass](evidence/T07.txt) · [Desktop capture](evidence/healthy.png) |
| T08 | A stopped API produced a refused connection and a desktop “No HTTP response” message. A running API with an invalid database connection returned a safe 500 on read and write, and the desktop identified the server error. After restoring configuration and restarting PostgreSQL and the API, the saved student was readable and fresh SQL matched the pre-outage snapshot. | [Pass](evidence/T08.txt) · [API offline](evidence/offline.png) · [Database unavailable](evidence/bad-db.png) · [Server log excerpt](evidence/server-excerpt.txt) |

## Verification method and scope

Each transcript contains the HTTP requests, statuses and response bodies plus fresh PostgreSQL reads. SQL snapshots cover students, equipment and borrowings in stable ID order. The intentional failure used the repository's rollback trigger on the disposable database. The second-insert witness and successful retry distinguish a transaction rollback from rejection before writing.

T07 used the production Avalonia window and its bound view-model commands, driven programmatically. The captures are renders of that window. T08 used a fresh desktop process for each outage capture and checked recovery through HTTP and SQL. Manual mouse and keyboard operation and recovery of an already-open desktop window were outside this run.

The desktop startup in `src/EquipmentBorrowing.Desktop/App.axaml.cs` injects an HTTP client into the view model. The desktop project references Application, Domain and API Contracts. The API configures the database context and repository.

## Earlier diagnosis and retest

The December 4 smoke run initially lost its disposable PostgreSQL process before migration. Keeping the server running through migration allowed the migration and rollback checks to complete. The December 5 acceptance run exercised all eight scenarios. [Earlier smoke evidence](evidence/smoke-and-rollback.txt)

## Team and acknowledgement

Wendell Hope Pasquil and Hannah Christine Rapal. ChatGPT assisted with implementation, verification and documentation.
