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
