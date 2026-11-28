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
