# Lab 5 acceptance record

Tested on December 4, 2026 against a disposable PostgreSQL 18 database. The full .NET solution built with zero warnings and zero errors. The original Lab 4 database was outside this test run.

| Test | Observed | Status |
|---|---|---|
| T01 | API served OpenAPI with 16 operations. Student listing and equipment availability returned 200. | Partial |
| T02 | Student management and eligibility acceptance sequence pending. | Not run |
| T03 | Equipment creation and editing acceptance sequence pending. | Not run |
| T04 | Return of a batch-created loan returned 200; repeating returned 409. Single issue and restart sequence pending. | Partial |
| T05 | Forced second insert returned 500 and the witness read 1/t. Fresh PostgreSQL queries showed four loans and both target items available before and after. Removing the trigger allowed the same two-item batch to return 201. Limit and other rejection subcases pending. | Partial |
| T06 | Student history returned the one returned and one active loan with related display data. Full search/filter/sort matrix pending. | Partial |
| T07 | API requests ran with the desktop closed. Desktop project built with the HTTP client wired. Interactive demo pending. | Partial |
| T08 | Faulted mutation returned safe 500. API outage, database outage and process restart sequence pending. | Partial |

## Diagnosis, correction and retest

The first migration attempt could not reach the disposable server after its launcher process exited. The retest kept the PostgreSQL process alive through migration and the HTTP checks. Migration 20261120105400_InitialPostgres then applied successfully.

The T05 trigger deliberately failed the second insert. After fresh readback, the trigger was removed and the identical checkout was retried successfully.

[Smoke and rollback execution log](evidence/smoke-and-rollback.txt)

## Team and acknowledgement

Wendell Hope Pasquil and Hannah Christine Rapal.

ChatGPT assisted with implementation, verification and documentation.
