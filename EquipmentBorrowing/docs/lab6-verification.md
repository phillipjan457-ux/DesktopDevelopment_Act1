# Lab 6 verification

The continued baseline is the annotated tag `lab5-submitted`, which resolves to
`07b59d5173836870a7db78276fc5abfdf3de18a5`.

## Milestone 1

- [x] Confirm Lab 5 baseline and create the Lab 6 branch.
- [x] Run the production ASP.NET Core API on a random loopback port with an isolated, migrated PostgreSQL database per scenario.
- [x] Verify TC6-U01 and TC6-U02 against API-01.
- [ ] Complete the remaining 20 automated objectives and the remaining API contracts.
- [ ] Verify MA6-01 and MA6-02 in the desktop app.
- [ ] Complete traceability, defect and retest records, and submission documentation.

## Run the Lab 6 checks

Use the .NET 10 SDK and a disposable PostgreSQL server bound to `127.0.0.1`
on a dedicated port other than 5432. The harness requires the `postgres`
maintenance database and an account permitted to create and drop its test
databases. Set `LAB6_POSTGRES_ADMIN` in the test shell to the connection string
for this instance, using credentials supplied locally. From the repository root:

~~~powershell
dotnet test .\EquipmentBorrowing\tests\EquipmentBorrowing.Tests
~~~

Each Lab 6 test creates a fresh `lab6_test_<guid>` database, applies the
production EF migrations, seeds fictitious S1–S4 and E1–E7, runs the production
API and drops the database during teardown. The read-only fixture uses
D = 2030-01-15 UTC. This milestone does not control the API clock for writes.

## Execution record

PostgreSQL 18, real ASP.NET Core loopback HTTP, and fresh PostgreSQL connections
for independent state checks. The test project built with zero warnings and
errors. The full test project passed 18 of 18 tests, including both new tests.
The existing SQLite tests are separate from the PostgreSQL evidence below.

| UC | BR | API | Scenario | xUnit method | Result and evidence |
| --- | --- | --- | --- | --- | --- |
| UC-01 | BR-05–07, BR-10, BR-19 | API-01 | TC6-U01 | `U01_CatalogContainsExactItemsAndReturnsEmptyArray` | Pass. HTTP 200 JSON from seven seeded items matched fresh SQL readback for IDs, codes, names and availability. Empty equipment table returned an empty array. |
| UC-02 | BR-10, BR-19 | API-01 | TC6-U02 | `U02_AvailabilityFilterExcludesBorrowedItemsAndReturnsEmptyArray` | Pass. HTTP 200 JSON contained only E2, E3, E6 and E7. Fresh SQL confirmed unchanged equipment values after the filtered read. With all items marked unavailable in the isolated fixture, the endpoint returned an empty array. |

## Milestone 2 — Borrowing reads

Four additional objectives passed on the production HTTP pipeline with a new
PostgreSQL database per test. All 22 project tests passed, with zero skipped.
Each new test compared fresh PostgreSQL snapshots of all three business tables
before and after the HTTP requests.

| UC | BR | API | Scenario | xUnit method | Result and evidence |
| --- | --- | --- | --- | --- | --- |
| UC-04 | BR-14, BR-19 | API-14 | TC6-U04 | `U04_ActiveBorrowingsContainOnlyTheThreeActiveLoans` | Pass. HTTP 200 returned E1, E4 and E5 with fixture IDs, dates and related student and equipment values. E3 was excluded. |
| UC-07 | BR-14, BR-19 | API-03, API-15 | TC6-U07 | `U07_StudentHistoryReturnsRelatedLoansEmptyAndMissing` | Pass. Student detail matched the catalog entry. S1 history contained E1 active and E3 returned. S4 history returned an empty array. An unknown student returned JSON 404. |
| UC-08 | BR-14, BR-19 | API-07, API-16 | TC6-U08 | `U08_EquipmentHistoryReturnsRelatedLoansEmptyAndMissing` | Pass. Equipment detail matched the loan references. E1 and E3 had their expected histories, E2 returned an empty array, and an unknown item returned JSON 404. |
| UC-09 | BR-17, BR-19 | API-14 | TC6-U09 | `U09_SearchStatusSortingAndTiesReturnExactOrder` | Pass. Exact loan IDs confirmed partial case-insensitive matches in all three supported fields, combined filters, all statuses, both sort fields and directions, stable ties, reset and no matches. |

Six of 22 Lab 6 automated objectives are verified. Borrowing and return
writes, catalog writes, edge and recovery checks, and both manual
acceptance checks remain open.

## Milestone 3 — Checkout and return

The test project built with zero warnings and zero errors. All 25 tests passed
with PostgreSQL 18 and no tests skipped. Each write scenario captures D once
from the host's local calendar date before starting the API on the same host.
Fixture dates are relative to D. The production clock is unchanged, so a run
spanning local midnight should be repeated. Read-only scenarios keep the
fixed fixture date recorded above.

| UC | BR | API | Scenario | xUnit method | Result and evidence |
| --- | --- | --- | --- | --- | --- |
| UC-03 | BR-08–11, BR-14–16, BR-19 | API-10, API-13 | TC6-U03 | `U03_SingleCheckoutPersistsLoanAndProvidesLocation` | Pass. HTTP 201 included a Location that returned HTTP 200 with the same active S4/E2 loan. Fresh PostgreSQL reads confirmed one new loan with the requested date and E2 unavailable. |
| UC-05 | BR-10, BR-13–14, BR-19 | API-12, API-13 | TC6-U05 | `U05_ReturnKeepsIdentityAndRejectsRepeatWithoutChanges` | Pass. HTTP 200 preserved the original S1/E1 loan identity, set the return date to D, and made E1 available in PostgreSQL. A repeat returned HTTP 409 and left all three business tables unchanged. |
| UC-06 | BR-08–12, BR-14–16, BR-19 | API-11 | TC6-U06 | `U06_MultiCheckoutPersistsTwoDistinctActiveLoans` | Pass. HTTP 201 returned two distinct S4 loan IDs for E2 and E6. Fresh PostgreSQL reads confirmed both active loans, both items unavailable, and no changes to unrelated rows. |

Nine of 22 automated objectives are verified. Catalog writes, failure and
recovery paths, and both desktop acceptance checks remain open.

## Milestone 4 — Student and equipment writes

All 30 project tests passed on the PostgreSQL 18 run with no skips. The
build had zero warnings and errors. Each scenario ran through the API with
a fresh migrated database and used independent SQL reads to verify saved state.

| UC | BR | API | Scenario | xUnit method | Result and evidence |
| --- | --- | --- | --- | --- | --- |
| UC-12 | BR-01–02, BR-16, BR-19 | API-03, API-04 | TC6-U12 | `U12_RegisterStudentReturnsLocationAndPersistsEligibleStudent` | Pass. HTTP 201 returned a generated ID, eligible default and a Location that returned the same student. SQL confirmed one new row with the submitted fields. |
| UC-13 | BR-01–03, BR-14, BR-16, BR-19 | API-02, API-03, API-05, API-15 | TC6-U13 | `U13_UpdateStudentPreservesActiveAndReturnedRelationships` | Pass. Matching search returned S1 and non-matching search returned an empty array. PUT and readback returned the changed name and contact under the same ID. Active and returned history stayed linked, and the borrowing table was unchanged. |
| UC-14 | BR-04, BR-08, BR-13–14, BR-19 | API-06, API-10, API-12 | TC6-U14 | `U14_RestrictedStudentCanReturnAndBorrowAgainAfterReenablement` | Pass. Restriction returned 200 and blocked issue with 409 and no persisted changes. S1 could return E1 while restricted. Re-enabling allowed issue of E2 with 201. SQL confirmed the original returned row and the new active row. |
| UC-15 | BR-05–06, BR-10, BR-16, BR-19 | API-07, API-08 | TC6-U15 | `U15_RegisterEquipmentPersistsAvailableItemAndRejectsDuplicate` | Pass. HTTP 201 returned new available EQ-008 with a working Location. SQL confirmed one new row. Duplicate EQ-001 returned 409 with unchanged state. |
| UC-16 | BR-05–07, BR-10, BR-14, BR-16, BR-19 | API-07, API-09, API-16 | TC6-U16 | `U16_UpdateEquipmentPreservesUnavailableStateAndHistory` | Pass. PUT and readback returned the new description under the same public ID. E1 stayed unavailable and its active borrowing history and database relationships were unchanged. |

All 14 use-case objectives have passed and all 16 API operations have been
exercised. The eight edge and recovery objectives, full protocol and OpenAPI
checks, and both manual acceptance checks remain open.

## Milestone 5 — Validation and limits

All 35 tests passed on PostgreSQL 18 with no skips and a clean build.
The three borrowing-limit subcases used separate databases. Error and
rejected-update checks compared fresh PostgreSQL state after each response.

| Scenario | UC / BR | API | xUnit method | Result and evidence |
| --- | --- | --- | --- | --- |
| TC6-E02 | UC-03, UC-06 / BR-08–12, BR-15 | API-10, API-11 | `E02_CheckoutEnforcesThreeActiveItemLimit` | Pass. S3 single and S1 multi returned 201 and reached exactly three active loans. S3 multi returned 409 with unchanged PostgreSQL state. |
| TC6-E03 | UC-03, UC-06, UC-09, UC-12, UC-15 / BR-08–12, BR-17–18 | API-04, API-08, API-10, API-11, API-14 | `E03_InvalidRequestsReturnSafeErrorsAndPreserveDatabase` | Pass. Invalid JSON, fields, dates and query returned 400. Missing resource and route returned 404, wrong method 405, unavailable equipment 409. Responses contained a JSON code and message. All business rows stayed unchanged. |
| TC6-E06 | UC-13, UC-16 / BR-02–03, BR-06–07, BR-14, BR-16 | API-05, API-09 | `E06_ClearOptionalFieldsAndRejectInvalidOrProtectedUpdates` | Pass. Clearing contact and description returned 200 and persisted nulls. Blank or protected updates returned 400 and duplicates returned 409. Rejected edits left all business rows unchanged. |

Seventeen of 22 objectives have passed. E01, E04, E05, E07 and E08,
OpenAPI consistency, and both desktop acceptance checks remain open.

## Milestone 6 — Rollback and stale availability

All 37 project tests passed against the disposable PostgreSQL 18 setup with
zero skipped. The build had zero warnings and errors.

| Scenario | UC / BR | API | xUnit method | Result and evidence |
| --- | --- | --- | --- | --- |
| TC6-E04 | UC-06 / BR-12, BR-15–16, BR-18 | API-11 | `E04_DeferredDatabaseFaultRollsBackBothItems` | Pass. A deferred PostgreSQL trigger fired on the attempted E2 borrowing insert. A sequence advanced exactly once and retained that evidence after rollback. The API returned safe JSON 500. A fresh PostgreSQL snapshot matched the baseline across all business tables. |
| TC6-E05 | UC-03, UC-06 / BR-10, BR-15–16 | API-10, API-11 | `E05_StaleCheckoutAndDuplicateActiveRowAreRejected` | Pass. A second HTTP client borrowed E2 with 201. The stale E6/E2 request returned 409. PostgreSQL independently rejected a second active E2 row with SQLSTATE 23505 on `UX_Borrowings_EquipmentId_Active`. The winning loan was preserved and E6 stayed available. |

Nineteen of 22 automated objectives have passed. E01, E07, E08, OpenAPI
consistency, and both desktop acceptance checks remain open.

## Milestone 7 — Identifier integrity and restart

The build completed with zero warnings and errors. All 39 project tests
passed with zero skipped against the disposable PostgreSQL 18 setup.

| Scenario | UC / BR | API | xUnit method | Result and evidence |
| --- | --- | --- | --- | --- |
| TC6-E01 | UC-12–13, UC-15–16 / BR-01, BR-03, BR-05, BR-07, BR-16 | API-04, API-05, API-08, API-09 | `E01_NormalizedDuplicatesAreRejectedByApiAndCanonicalKeysByDatabase` | Pass. Student and equipment create and update rejected case and whitespace variations with 409. Direct SQL inserts of the existing canonical keys failed with SQLSTATE 23505 on the respective primary keys. An independent PostgreSQL snapshot stayed unchanged after each rejection. The normalization assertions apply at the API boundary. |
| TC6-E08 | UC-03, UC-05, UC-12, UC-15 / BR-13–14, BR-19 | API-03, API-07, API-10, API-12, API-13 | `E08_SavedRecordsAndReturnedHistorySurviveApiRestart` | Pass. Independent PostgreSQL connections confirmed student and equipment identity, the active loan and unavailable item, then the returned loan with the item available. The harness stopped and relaunched the actual API process against the same database. New HTTP reads returned the same student, equipment and returned loan, and the PostgreSQL snapshot matched the pre-restart state. |

Twenty-one of 22 automated objectives have passed. E07, OpenAPI
consistency, and both desktop acceptance checks remain open.

## Milestone 8 — Desktop transport and checkout confirmation

All 42 tests passed with no skips. The build had zero warnings and errors.
The tests exercised the same HTTP adapter used by the Avalonia app.

| Scenario | UC / BR | API | xUnit method | Result and evidence |
| --- | --- | --- | --- | --- |
| TC6-E07a | UC-03, UC-06 / BR-18–19 | API-10 | `E07a_UnreachableApiProducesNoResponseAndNoRetry` | Pass. The test handler raised a connection error before any HTTP response. The adapter told the caller to verify the result before retrying and sent exactly one request. |
| TC6-E07b | UC-03, UC-06 / BR-18–19 | API-11 | `E07b_ReachableServerErrorProducesSafeFeedbackAndPreservesState` | Pass. The real API returned HTTP 500 on a controlled PostgreSQL failure. The adapter displayed safe server-error feedback and sent one request. Fresh PostgreSQL state matched the baseline. |
| TC6-E07c | UC-03, UC-06 / BR-18–19 | API-11 | `E07c_LostCheckoutResponseRequiresReadbackWithoutRetry` | Pass. The handler discarded the real API's 201 before the adapter could see it. The adapter directed the caller to refresh and sent one request. Independent PostgreSQL readback found both active loans and both items unavailable before any retry or further action. |

E07c simulates loss of the HTTP acknowledgement after a successful commit.
It does not interrupt the network connection between PostgreSQL and the API.
All 22 automated scenario objectives have passed. OpenAPI consistency and
both rendered desktop acceptance checks remain open.

## Final checkpoint — OpenAPI and desktop acceptance

`PublishedContractMatchesTheSixteenLab5Operations` retrieved the live
`/openapi/v1.json` from the independently running API. It passed checks for
the exact 16 method/path pairs, JSON response schemas, declared status codes,
and named request and response fields. All 43 project tests passed with zero
skipped on PostgreSQL 18. The build had zero warnings and errors.

Source inspection for MA6-02 confirmed that `App.axaml.cs` configures an
`HttpClient` and registers `HttpEquipmentBorrowingOperations` as the desktop
implementation of `IEquipmentBorrowingOperations`. The desktop project does
not reference the infrastructure or API project. The independent API test
harness starts without Avalonia.

### Manual acceptance procedure

Use a separate disposable, migrated and seeded PostgreSQL database and the
API and desktop run commands in the repository README. The Lab 5 seed can
be used in a fresh database named `lab5_acceptance_lab6_manual`. Enter
credentials locally and keep them out of screenshots and commits.

- **MA6-01.** While connected to the disposable
  database in psql, run the SQL below. During the delay, click **Refresh** in
  Equipment and check that the loading status appears and that the window can
  still move or resize. Wait for refresh to finish. Stop the API, click
  **Refresh**, and record the connection error. Start the API again and
  refresh to confirm recovery. Compare fresh table snapshots before and after.
- **MA6-02.** With the desktop closed,
  query the equipment endpoint to confirm HTTP 200, then open the desktop
  and load Equipment. Create a new available item from a separate PowerShell
  window using the command below. Record HTTP 201, the new row in PostgreSQL,
  and its appearance in Equipment after clicking **Refresh**.

~~~sql
BEGIN;
LOCK TABLE "Equipment" IN ACCESS EXCLUSIVE MODE;
SELECT pg_sleep(10);
COMMIT;
~~~

~~~powershell
Invoke-WebRequest -UseBasicParsing 'http://127.0.0.1:51895/api/v1/equipment'
Invoke-WebRequest -UseBasicParsing 'http://127.0.0.1:51895/api/v1/equipment' -Method Post -ContentType 'application/json' -Body '{"equipmentCode":"EQ-008","name":"Lab 6 acceptance light","description":null}'
~~~

### Observed manual results

- **MA6-01 — Responsiveness and recovery verified.** pgAdmin completed the delay
  in 10.515 seconds on the disposable database. The operator confirmed that
  Loading from the API appeared, the window could be resized during loading,
  and the app returned to Up to date. Earlier screenshots captured the
  unavailable-API message and a successful refresh after recovery.

- **MA6-02 — Desktop synchronization verified.** The separate PowerShell GET
  returned HTTP 200. pgAdmin showed one EQ-008 row with
  IsActivelyBorrowed = false in the disposable database. The desktop showed
  Lab 6 acceptance light, ID EQ-008, Borrowed: False, and Up to date after
  refresh. The manual POST status was not captured. The automated registration
  test separately verified HTTP 201.

After the final
commit is verified, tag that revision `lab6-submitted` and push the tag.
