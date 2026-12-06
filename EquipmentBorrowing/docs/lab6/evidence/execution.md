# xUnit execution evidence

Rows below were extracted from the final Visual Studio TRX result. The runner regenerates the full request/response transcript in TestResults/lab6.trx.

| Test | Outcome | Duration |
|---|---|---|
| `E01_NormalizedUnique` | Passed | 00:00:01.7714839 |
| `E02_Limit(s: 1, batch: True, status: 201)` | Passed | 00:00:00.4413833 |
| `E02_Limit(s: 3, batch: False, status: 201)` | Passed | 00:00:00.4339105 |
| `E02_Limit(s: 3, batch: True, status: 409)` | Passed | 00:00:00.5080467 |
| `E03_Protocol` | Passed | 00:00:00.5984304 |
| `E04_Rollback` | Passed | 00:00:01.4036633 |
| `E05_StaleActive` | Passed | 00:00:00.8268200 |
| `E06_OptionalAndProtected` | Passed | 00:00:01.3960506 |
| `E07_TransportAndCommitOutcome` | Passed | 00:00:02.7362786 |
| `E08_FreshStateAndRestart` | Passed | 00:00:02.6814534 |
| `OpenApiMatchesLab5Catalog` | Passed | 00:00:00.0071703 |
| `U01_Catalog` | Passed | 00:00:00.5383057 |
| `U02_Available` | Passed | 00:00:00.2098927 |
| `U03_Issue` | Passed | 00:00:00.4201428 |
| `U04_Active` | Passed | 00:00:00.6302151 |
| `U05_Return` | Passed | 00:00:01.8000540 |
| `U06_Batch` | Passed | 00:00:00.3964457 |
| `U07_StudentHistory` | Passed | 00:00:00.4094815 |
| `U08_ItemHistory` | Passed | 00:00:00.5660573 |
| `U09_SearchSort` | Passed | 00:00:02.4149792 |
| `U12_RegisterStudent` | Passed | 00:00:00.2610999 |
| `U13_EditStudent` | Passed | 00:00:00.8688807 |
| `U14_Eligibility` | Passed | 00:00:01.6170522 |
| `U15_RegisterEquipment` | Passed | 00:00:00.6032544 |
| `U16_EditEquipment` | Passed | 00:00:00.5508831 |
| `GetByIdAsync_ReturnsSeededStudent` | Passed | 00:00:00.0079105 |
