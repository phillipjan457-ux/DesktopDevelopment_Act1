# Lab 5 milestone checklist

Lab 4 submitted revision: da01dd3d1f20390228c18c34924841bfdc68fd79 (confirmed by the submitter).

- [x] Identify the original Lab 4 revision and current working branch.
- [ ] Verify the baseline build, migrations and workflows.
- [x] Implement API-01 through API-16 and publish OpenAPI. Local smoke checks verified 16 published operations and JSON responses for invalid input (400), unknown route (404), wrong method (405), and a deliberately unavailable database (500). Selected database-backed workflows have since been verified as recorded below.
- [x] Generate the stable public ID migration and inspect its PostgreSQL SQL.
- [ ] Verify the migration on disposable PostgreSQL, including ID stability and borrowing history. Fresh migrations and stable IDs after edits passed. Existing-row backfill remains pending.
- [ ] Verify PostgreSQL integrity, atomic checkout and unknown commit handling.
- [x] Switch Avalonia to asynchronous HTTP. Build and live borrowing/return smoke checks passed. Full T07 and T08 demonstrations remain pending.
- [ ] Run T01 through T08 against a disposable PostgreSQL database and record evidence.
- [ ] Complete setup, architecture, traceability and final revision documentation.
- [ ] Submit the final revision and lab5-submitted tag. Git commits and pushes are reserved for the submitter.

## PostgreSQL verification checkpoint

Local PostgreSQL 18.6, disposable database, API at http://127.0.0.1:51895.

- Fresh database migration applied InitialPostgres and Lab5PublicIdentifiers.
- Equipment create, edit and readback preserved the public ID while changing the equipment code and clearing the description.
- Student create, single-item checkout and student number edit preserved the student public ID and the active loan relationship.
- A mixed-availability checkout returned HTTP 409. Fresh API reads showed the spare was still available and its borrowing history was empty.
- A two-item checkout with a deferred test trigger installed returned HTTP 500. A direct PostgreSQL read showed LAB5-543CC0E8 and LAB5-ROLLBACK-22110BBF each had IsActivelyBorrowed = false and zero borrowing rows. The trigger and function were removed. The API log line identifying the exception and the response body were not captured for this run.
- Existing-row migration backfill, restart verification and the full T01–T08 acceptance record remain pending.

## Transaction failure retest

On a separate local PostgreSQL 18 instance, both migrations applied and the API built with zero warnings and errors. A deferred trigger forced a failure during commit of a two-item checkout. HTTP returned 500 with code server_error and message "The API could not complete the request." The API log retained the original "Lab 5 deliberate commit failure" exception. A fresh SQL query showed LAB5-E1 and LAB5-E2 both available and zero borrowing rows. After removing the trigger and function, the same checkout succeeded with two loans. The isolated server was stopped.

## Desktop HTTP verification checkpoint

The Avalonia window loaded an active Camera loan from the local API backed by disposable PostgreSQL. Returning it through the desktop showed success and refreshed the active list to empty. The Equipment screen showed the Camera available again. Borrowing it through the desktop showed success and refreshed the available list. The adapter separately passed simulated HTTP 400, HTTP 500 and connection failure checks. Full T07 and live T08 evidence remain pending.
## Final verification checkpoint

- T01 HTTP assertions and unchanged database snapshots passed. The OpenAPI audit checked all 16 methods and routes, declared statuses, and schema field names.
- T02–T06 passed with captured HTTP and PostgreSQL evidence.
- T07 and T08 have live production HTTP adapter and database evidence, including external refresh, no HTTP response versus HTTP 500, and recovery after restarting the API. The rendered desktop walkthrough is partial. Lost commit acknowledgement and migration backfill on pre-existing rows were not exercised.
- Final commit, push, and submission tag are reserved for the submitter.
