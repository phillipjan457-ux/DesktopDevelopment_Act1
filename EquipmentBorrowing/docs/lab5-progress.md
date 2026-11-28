# Lab 5 milestone checklist

Lab 4 submitted revision: da01dd3d1f20390228c18c34924841bfdc68fd79 (confirmed by the submitter).

- [x] Identify the original Lab 4 revision and current working branch.
- [ ] Verify the baseline build, migrations and workflows.
- [x] Implement API-01 through API-16 and publish OpenAPI. Local smoke checks verified 16 published operations and JSON responses for invalid input (400), unknown route (404), wrong method (405), and a deliberately unavailable database (500). Successful database-backed workflows remain unverified.
- [x] Generate the stable public ID migration and inspect its PostgreSQL SQL.
- [ ] Verify the migration on disposable PostgreSQL, including ID stability and borrowing history. SQL generated successfully; the local database update did not complete.
- [ ] Verify PostgreSQL integrity, atomic checkout and unknown commit handling.
- [ ] Switch Avalonia to asynchronous HTTP and verify refresh/error feedback.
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
- Existing-row migration backfill, successful multi-item checkout, restart verification and the full T01–T08 acceptance record remain pending.
