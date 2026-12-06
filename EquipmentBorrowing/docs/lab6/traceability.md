# Lab 6 traceability

Wendell Hope Pasquil and Hannah Christine Rapal. The numbered rules and routes follow the instructor’s Lab 4 and Lab 5 references. Select a method to open its source and match the method name to the [executed test rows](evidence/execution.md).

| Use case | Business rules | API | TC6 scenarios and actual methods | Execution |
|---|---|---|---|---|
| UC-01 | BR-05–07,10,19 | API-01 | [U01_Catalog](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E07_TransportAndCommitOutcome](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| UC-02 | BR-10,19 | API-01 | [U02_Available](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs) | Passed |
| UC-03 | BR-08–11,14–16,19 | API-10,13 | [U03_Issue](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E02_Limit](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E03_Protocol](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E05_StaleActive](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E07_TransportAndCommitOutcome](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E08_FreshStateAndRestart](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| UC-04 | BR-14,19 | API-14 | [U04_Active](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U09_SearchSort](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs) | Passed |
| UC-05 | BR-10,13–14,19 | API-12,13 | [U05_Return](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U14_Eligibility](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E08_FreshStateAndRestart](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| UC-06 | BR-08–12,14–16,19 | API-11 | [U06_Batch](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E02_Limit](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E03_Protocol](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E04_Rollback](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E05_StaleActive](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E07_TransportAndCommitOutcome](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| UC-07 | BR-14,19 | API-03,15 | [U07_StudentHistory](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs) | Passed |
| UC-08 | BR-14,19 | API-07,16 | [U08_ItemHistory](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U16_EditEquipment](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs) | Passed |
| UC-09 | BR-17,19 | API-14 | [U09_SearchSort](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E03_Protocol](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| UC-12 | BR-01–02,16,19 | API-03,04 | [U12_RegisterStudent](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E01_NormalizedUnique](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E08_FreshStateAndRestart](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| UC-13 | BR-01–03,14,16,19 | API-02,03,05,15 | [U13_EditStudent](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E01_NormalizedUnique](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E06_OptionalAndProtected](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| UC-14 | BR-04,08,13–14,19 | API-06,10,12 | [U14_Eligibility](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs) | Passed |
| UC-15 | BR-05–06,10,16,19 | API-07,08 | [U15_RegisterEquipment](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E01_NormalizedUnique](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E08_FreshStateAndRestart](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| UC-16 | BR-05–07,10,14,16,19 | API-07,09,16 | [U16_EditEquipment](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E01_NormalizedUnique](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E06_OptionalAndProtected](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |

## HTTP contracts

All routes use a running ASP.NET Core process on loopback. OpenApiMatchesLab5Catalog checks the published contract separately.

| API | Verified by real HTTP calls in | Execution |
|---|---|---|
| API-01 | [U01_Catalog](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U02_Available](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs) | Passed |
| API-02 | [U13_EditStudent](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs) | Passed |
| API-03 | [U07_StudentHistory](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U12_RegisterStudent](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U13_EditStudent](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs) | Passed |
| API-04 | [U12_RegisterStudent](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E01_NormalizedUnique](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| API-05 | [U13_EditStudent](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E01_NormalizedUnique](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E06_OptionalAndProtected](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| API-06 | [U14_Eligibility](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs) | Passed |
| API-07 | [U08_ItemHistory](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U15_RegisterEquipment](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U16_EditEquipment](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs) | Passed |
| API-08 | [U15_RegisterEquipment](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E01_NormalizedUnique](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| API-09 | [U16_EditEquipment](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E01_NormalizedUnique](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E06_OptionalAndProtected](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| API-10 | [U03_Issue](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U14_Eligibility](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E02_Limit](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E03_Protocol](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E05_StaleActive](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E07_TransportAndCommitOutcome](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E08_FreshStateAndRestart](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| API-11 | [U06_Batch](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E02_Limit](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E03_Protocol](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E04_Rollback](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E05_StaleActive](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs), [E07_TransportAndCommitOutcome](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| API-12 | [U05_Return](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U14_Eligibility](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E08_FreshStateAndRestart](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| API-13 | [U03_Issue](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U05_Return](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E08_FreshStateAndRestart](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| API-14 | [U04_Active](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U09_SearchSort](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [E03_Protocol](../../tests/EquipmentBorrowing.Tests/Lab6/EdgeCases.cs) | Passed |
| API-15 | [U07_StudentHistory](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U13_EditStudent](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs) | Passed |
| API-16 | [U08_ItemHistory](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs), [U16_EditEquipment](../../tests/EquipmentBorrowing.Tests/Lab6/UseCases.cs) | Passed |

[MA6-01 and MA6-02 observation record](manual-acceptance.md)
