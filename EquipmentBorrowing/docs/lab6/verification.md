# Lab 6 verification and defects

Wendell Hope Pasquil and Hannah Christine Rapal

## Baseline and environment

Git resolved the annotated tag `lab5-submitted^{}` to commit `34ce59a841d6d3ad37b0a02680cbf32d8bae5c0f`. The Lab 6 branch started at that commit. Its final submission reference is reserved for the completed `lab6-submitted` tag after the human observations have been committed.

The test assembly runs on Windows and .NET 10. The documented runner launches real Kestrel and a private PostgreSQL 18 cluster. It migrates a new database using the existing Lab 4 migration. Only the runner's loopback database and test role are accepted. Each xUnit invocation resets the fixture, including each of the three borrowing-limit cases. Identifiers are resolved by student number and equipment code. The fixture SQL and API testing clock both use D = **2026-11-10**. Normal API launches retain the local system clock.

## Execution evidence

Final run on December 6, 2026: the solution built with zero warnings and errors. All 26 xUnit invocations passed, zero failed and zero were skipped (32 seconds of test execution). The 22 required objectives produced 24 test invocations because E02 has three independent inputs. The OpenAPI check and one earlier student repository test account for the other two. The migrated disposable PostgreSQL server shut down cleanly.

[Machine-derived xUnit outcomes](evidence/execution.md) · [HTTP and recovery excerpts](evidence/recovery.txt) · [Initial failing assertions](evidence/initial-failures.txt) · [UC, rule, API and actual test matrix](traceability.md)

| Scenario | What the assertion verifies |
|---|---|
| U01–U02 | All seven identifiers, names and availability flags, exact available membership, empty catalog and empty available filter. |
| U03–U06 | Issue and follow Location, active memberships, identity and date on return, repeat-return rejection, and both item/loan pairs after a batch. |
| U07–U09 | Student and equipment relationships, empty and unknown subjects, partial searches, combined filters, date ordering, stable tie breaks and clear criteria. |
| U12–U16 | New record defaults and Location, search success/no match, durable edits, eligibility transitions, retained history, and equipment availability protection. |
| E01 | Both create and update reject normalized duplicates. Bypassing the API yields PostgreSQL unique violation 23505 for both entity types. |
| E02 | Three independently reset cases exercise exactly three loans through single and batch checkout, and reject a batch that exceeds three without changing either item. |
| E03 | Malformed JSON, protected fields, invalid date, duplicate equipment in a request, invalid filter, missing record/route, wrong method and business conflict produce safe errors with unchanged database state. |
| E04 | A trigger on the second insert can see the earlier uncommitted row. Its sequence witness survives rollback. A separate connection reads the original three-table snapshot after the real HTTP 500. |
| E05 | A client that saw E2 available receives 409 after another request takes it. A direct attempt to insert a second active E2 row raises PostgreSQL 23505. E6 remains available. |
| E06 | Updating optional contact and description to null clears stored fields. Invalid, duplicate and protected changes preserve the row and its active history. |
| E07 | A read transport double produces no HTTP response. A real database fault produces an HTTP 500. A separate handler forwards a real issue request, confirms receipt of 201, then discards its acknowledgement. The desktop reports uncertainty and blocks another write until refresh. |
| E08 | A real API process is stopped and a new process starts on the same test database. Fresh SQL joins and API detail reads confirm the created student, item, returned loan and same IDs survived. |
| OpenAPI | Sixteen published methods/routes and operation IDs. Checks cover required request types, success/error schemas, response codes and creation Location headers. |

SQL readbacks open new Npgsql connections with pooling disabled. The E07 transport doubles model client behaviour. PostgreSQL readbacks independently establish what persisted. The retained legacy in-memory student lookup is a separate regression check. [Manual observations and submission steps](manual-acceptance.md)

## Defects, corrections and retests

| Issue | Expected and observed | Layer and correction | Retest |
|---|---|---|---|
| D01 — lost acknowledgement | The user should know an issue may already have committed. The initial full suite returned 25 passed and one failed. The desktop displayed a generic connection message even though the application had internally marked the outcome unknown. | Desktop HTTP client. On transport loss during a write, explain that the outcome is unknown and direct the user to reconnect and check the saved state. Read failures retain the read-only connection message. Related to E07, BR-18–19 and API-10. | The focused E07 retest passed the wording and no-retry checks, then exposed D02. |
| D02 — successful refresh retained failure styling | After repair of D01, the focused E07 retest read exactly one S4 loan, unavailable E2 and one transmitted write. Data recovery succeeded, but the desktop still exposed the prior failure flag. | Desktop view model. Clear success and failure flags at the start of each new operation. A current failure still sets failure feedback, including a partial save followed by a failed refresh. Related to E07, BR-18–19 and MA6-01. | The final E07 result checks both flags after refresh, plus committed data and the transmitted write count. See the linked execution report. |

The two MA6 checks require a person to operate the desktop and record what was visible. The worksheet retains their pending status until an observer supplies those results.
