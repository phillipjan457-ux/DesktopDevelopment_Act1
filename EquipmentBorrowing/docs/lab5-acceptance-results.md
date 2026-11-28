# Lab 5 Acceptance Results

## T01 Independent API reads

PostgreSQL 18, isolated seeded database. Expected: correct catalog and histories, empty array, HTTP 404/405, and no writes. Observed: all HTTP read and routing assertions below passed. A follow-up audit on the merged build checked all 16 methods and paths, declared response statuses, and JSON schema property names against the endpoint catalog.

### HTTP capture

```text
GET /api/v1/equipment => 200 [{"id":"14d4bc34-3d5e-4590-9b03-301220c3a60e","equipmentCode":"EQ-001","name":"Camera","description":null,"isAvailable":false},{"id":"d10a5616-83c1-4ad9-9ff8-602af39b4fdc","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true},{"id":"159a3510-8d30-4c5f-a8a3-bd1996693894","equipmentCode":"EQ-005","name":"Microphone","description":null,"isAvailable":false},{"id":"473a2190-bb6d-4fdf-82e2-aa04a8fcbc4d","equipmentCode":"EQ-003","name":"Projector","description":null,"isAvailable":true},{"id":"184061d9-43d5-4b9c-96b8-5f841039ce3d","equipmentCode":"EQ-007","name":"Speaker","description":null,"isAvailable":true},{"id":"866b7c06-9a69-46d7-ae33-85db099680d1","equipmentCode":"EQ-004","name":"Tablet","description":null,"isAvailable":false},{"id":"fd108ac0-19a8-425e-883f-47cb8646e7b8","equipmentCode":"EQ-006","name":"Tripod","description":null,"isAvailable":true}]
GET /api/v1/equipment?available=true => 200 [{"id":"d10a5616-83c1-4ad9-9ff8-602af39b4fdc","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true},{"id":"473a2190-bb6d-4fdf-82e2-aa04a8fcbc4d","equipmentCode":"EQ-003","name":"Projector","description":null,"isAvailable":true},{"id":"184061d9-43d5-4b9c-96b8-5f841039ce3d","equipmentCode":"EQ-007","name":"Speaker","description":null,"isAvailable":true},{"id":"fd108ac0-19a8-425e-883f-47cb8646e7b8","equipmentCode":"EQ-006","name":"Tripod","description":null,"isAvailable":true}]
GET /api/v1/students => 200 [{"id":"c07ff287-4dfd-4031-bc2c-b3040db26a37","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true},{"id":"4bba7c10-45b8-432c-81bb-378af5c06e19","studentNumber":"ST-200","fullName":"Ben Diaz","contact":null,"isEligible":false},{"id":"a3c4938c-36b0-4172-88a0-e22ed4193bea","studentNumber":"ST-300","fullName":"Cara Lim","contact":null,"isEligible":true},{"id":"2c8f7a31-96a6-4872-b168-61232e3f65ba","studentNumber":"ST-400","fullName":"Dani Ong","contact":null,"isEligible":true}]
GET /api/v1/students/c07ff287-4dfd-4031-bc2c-b3040db26a37 => 200 {"id":"c07ff287-4dfd-4031-bc2c-b3040db26a37","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true}
GET /api/v1/equipment/14d4bc34-3d5e-4590-9b03-301220c3a60e => 200 {"id":"14d4bc34-3d5e-4590-9b03-301220c3a60e","equipmentCode":"EQ-001","name":"Camera","description":null,"isAvailable":false}
GET /api/v1/students/c07ff287-4dfd-4031-bc2c-b3040db26a37/borrowings => 200 [{"id":"23a082bc-ab24-4016-9a3b-ddf426468f56","studentId":"c07ff287-4dfd-4031-bc2c-b3040db26a37","equipmentId":"14d4bc34-3d5e-4590-9b03-301220c3a60e","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"73f44177-30f4-4b81-a12e-ad2ddba2b20f","studentId":"c07ff287-4dfd-4031-bc2c-b3040db26a37","equipmentId":"473a2190-bb6d-4fdf-82e2-aa04a8fcbc4d","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"}]
GET /api/v1/equipment/14d4bc34-3d5e-4590-9b03-301220c3a60e/borrowings => 200 [{"id":"23a082bc-ab24-4016-9a3b-ddf426468f56","studentId":"c07ff287-4dfd-4031-bc2c-b3040db26a37","equipmentId":"14d4bc34-3d5e-4590-9b03-301220c3a60e","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"}]
GET /api/v1/borrowings/23a082bc-ab24-4016-9a3b-ddf426468f56 => 200 {"id":"23a082bc-ab24-4016-9a3b-ddf426468f56","studentId":"c07ff287-4dfd-4031-bc2c-b3040db26a37","equipmentId":"14d4bc34-3d5e-4590-9b03-301220c3a60e","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"}
GET /api/v1/borrowings?status=Active => 200 [{"id":"23a082bc-ab24-4016-9a3b-ddf426468f56","studentId":"c07ff287-4dfd-4031-bc2c-b3040db26a37","equipmentId":"14d4bc34-3d5e-4590-9b03-301220c3a60e","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"30f37d57-58c4-42c0-bfbc-91149cd66b35","studentId":"a3c4938c-36b0-4172-88a0-e22ed4193bea","equipmentId":"866b7c06-9a69-46d7-ae33-85db099680d1","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-004","equipmentName":"Tablet"},{"id":"9e0a37e6-8363-4165-b2a0-40a760f0a66d","studentId":"a3c4938c-36b0-4172-88a0-e22ed4193bea","equipmentId":"159a3510-8d30-4c5f-a8a3-bd1996693894","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-005","equipmentName":"Microphone"}]
GET /api/v1/students/2c8f7a31-96a6-4872-b168-61232e3f65ba/borrowings => 200 []
GET /api/v1/students/3fa4eeab-c33c-4108-b0f0-5aaf9d57214b => 404 {"code":"student_not_found","message":"Student was not found."}
GET /api/v1/equipment/3fa4eeab-c33c-4108-b0f0-5aaf9d57214b => 404 {"code":"equipment_not_found","message":"Equipment was not found."}
GET /api/v1/borrowings/3fa4eeab-c33c-4108-b0f0-5aaf9d57214b => 404 {"code":"borrowing_not_found","message":"Borrowing record was not found."}
GET /api/v1/students/3fa4eeab-c33c-4108-b0f0-5aaf9d57214b/borrowings => 404 {"code":"student_not_found","message":"Student was not found."}
GET /api/v1/equipment/3fa4eeab-c33c-4108-b0f0-5aaf9d57214b/borrowings => 404 {"code":"equipment_not_found","message":"Equipment was not found."}
GET /missing => 404 {"code":"not_found","message":"The requested route was not found."}
DELETE /api/v1/equipment => 405 {"code":"method_not_allowed","message":"This HTTP method is not supported for the route."}
```

### Independent PostgreSQL snapshots

Snapshots were identical before and after the HTTP run. The query read every row from Students, Equipment and Borrowings.

```text
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "c07ff287-4dfd-4031-bc2c-b3040db26a37", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "4bba7c10-45b8-432c-81bb-378af5c06e19", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "a3c4938c-36b0-4172-88a0-e22ed4193bea", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "2c8f7a31-96a6-4872-b168-61232e3f65ba", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "14d4bc34-3d5e-4590-9b03-301220c3a60e", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "d10a5616-83c1-4ad9-9ff8-602af39b4fdc", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "473a2190-bb6d-4fdf-82e2-aa04a8fcbc4d", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "866b7c06-9a69-46d7-ae33-85db099680d1", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "159a3510-8d30-4c5f-a8a3-bd1996693894", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "fd108ac0-19a8-425e-883f-47cb8646e7b8", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "184061d9-43d5-4b9c-96b8-5f841039ce3d", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "23a082bc-ab24-4016-9a3b-ddf426468f56", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 0, "BorrowId": "30f37d57-58c4-42c0-bfbc-91149cd66b35", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 1, "BorrowId": "73f44177-30f4-4b81-a12e-ad2ddba2b20f", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "9e0a37e6-8363-4165-b2a0-40a760f0a66d", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
```

## T02 Catalog acceptance

Expected: Persist valid catalog changes and preserve existing borrowing relationships across API restart.
Observed: PASS. HTTP and PostgreSQL assertions passed, including readback after restarting the API.

### HTTP capture

```text
GET /api/v1/students  => 200 [{"id":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true},{"id":"b7099d96-08a0-4e5a-a0d3-9ca62a18a5c4","studentNumber":"ST-200","fullName":"Ben Diaz","contact":null,"isEligible":false},{"id":"3d7e838f-e89b-4355-91e3-7df7ffa5d3ba","studentNumber":"ST-300","fullName":"Cara Lim","contact":null,"isEligible":true},{"id":"a1ad8faf-2d88-4d2f-9e5a-3f616004caeb","studentNumber":"ST-400","fullName":"Dani Ong","contact":null,"isEligible":true}] Location=
GET /api/v1/equipment  => 200 [{"id":"5044745e-85b6-43de-8eba-9be9ece686f5","equipmentCode":"EQ-001","name":"Camera","description":null,"isAvailable":false},{"id":"624f7551-55c4-413f-a0fd-5701e393b643","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true},{"id":"0acc15f6-52e8-48cc-af70-1c1f1b78b024","equipmentCode":"EQ-005","name":"Microphone","description":null,"isAvailable":false},{"id":"0dc0f403-d62f-4bcb-8c92-becb1666707c","equipmentCode":"EQ-003","name":"Projector","description":null,"isAvailable":true},{"id":"b5c2cd3c-29cf-4ba6-a924-2f9f4ba29b8f","equipmentCode":"EQ-007","name":"Speaker","description":null,"isAvailable":true},{"id":"a3744305-230a-4e9c-ad76-3974056f653b","equipmentCode":"EQ-004","name":"Tablet","description":null,"isAvailable":false},{"id":"fa94e5dd-3b83-41cd-9aed-162890509740","equipmentCode":"EQ-006","name":"Tripod","description":null,"isAvailable":true}] Location=
GET /api/v1/students/b1a3818f-1f59-400c-aa7a-e4b3d8581752/borrowings  => 200 [{"id":"38abeae7-347b-4f98-89f7-542069575f3b","studentId":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","equipmentId":"5044745e-85b6-43de-8eba-9be9ece686f5","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"1affbced-c922-4c0d-ad33-23c8ef72325c","studentId":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","equipmentId":"0dc0f403-d62f-4bcb-8c92-becb1666707c","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"}] Location=
POST /api/v1/students {"studentNumber":"ST-500","fullName":"Eli Tan","contact":null} => 201 {"id":"b1b10827-5d57-4cf0-916d-98f0f7bd7f5c","studentNumber":"ST-500","fullName":"Eli Tan","contact":null,"isEligible":true} Location=http://127.0.0.1:51896/api/v1/students/b1b10827-5d57-4cf0-916d-98f0f7bd7f5c
GET /api/v1/students/b1b10827-5d57-4cf0-916d-98f0f7bd7f5c  => 200 {"id":"b1b10827-5d57-4cf0-916d-98f0f7bd7f5c","studentNumber":"ST-500","fullName":"Eli Tan","contact":null,"isEligible":true} Location=
PUT /api/v1/students/b1b10827-5d57-4cf0-916d-98f0f7bd7f5c {"studentNumber":"ST-500","fullName":"Eli Tan Edited","contact":"test@example.invalid"} => 200 {"id":"b1b10827-5d57-4cf0-916d-98f0f7bd7f5c","studentNumber":"ST-500","fullName":"Eli Tan Edited","contact":"test@example.invalid","isEligible":true} Location=
POST /api/v1/students {"studentNumber":"ST-501","fullName":" "} => 400 {"code":"invalid_request","message":"The identifier and name are required."} Location=
POST /api/v1/students {"studentNumber":" st-100 ","fullName":"Duplicate"} => 409 {"code":"duplicate_identifier","message":"That student ID is already registered."} Location=
PATCH /api/v1/students/b1a3818f-1f59-400c-aa7a-e4b3d8581752/eligibility {"isEligible":false} => 200 {"id":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":false} Location=
GET /api/v1/students/b1a3818f-1f59-400c-aa7a-e4b3d8581752/borrowings  => 200 [{"id":"38abeae7-347b-4f98-89f7-542069575f3b","studentId":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","equipmentId":"5044745e-85b6-43de-8eba-9be9ece686f5","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"1affbced-c922-4c0d-ad33-23c8ef72325c","studentId":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","equipmentId":"0dc0f403-d62f-4bcb-8c92-becb1666707c","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"}] Location=
POST /api/v1/borrowings {"expectedReturnDate":"2026-12-01","studentId":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","equipmentId":"624f7551-55c4-413f-a0fd-5701e393b643"} => 409 {"code":"checkout_conflict","message":"Student is not authorized to borrow equipment."} Location=
POST /api/v1/borrowings/38abeae7-347b-4f98-89f7-542069575f3b/return {} => 200 {"id":"38abeae7-347b-4f98-89f7-542069575f3b","studentId":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","equipmentId":"5044745e-85b6-43de-8eba-9be9ece686f5","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":"2026-11-29","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"} Location=
PATCH /api/v1/students/b1a3818f-1f59-400c-aa7a-e4b3d8581752/eligibility {"isEligible":true} => 200 {"id":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true} Location=
POST /api/v1/borrowings {"expectedReturnDate":"2026-12-01","studentId":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","equipmentId":"624f7551-55c4-413f-a0fd-5701e393b643"} => 201 {"id":"069f072e-5aa1-4d7e-bdf8-0cd8a8437722","studentId":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","equipmentId":"624f7551-55c4-413f-a0fd-5701e393b643","borrowedDate":"2026-11-29","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-002","equipmentName":"Laptop"} Location=http://127.0.0.1:51896/api/v1/borrowings/069f072e-5aa1-4d7e-bdf8-0cd8a8437722
PATCH /api/v1/students/b1a3818f-1f59-400c-aa7a-e4b3d8581752/eligibility {"isEligible":true} => 200 {"id":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true} Location=
GET /api/v1/students/b1b10827-5d57-4cf0-916d-98f0f7bd7f5c  => 200 {"id":"b1b10827-5d57-4cf0-916d-98f0f7bd7f5c","studentNumber":"ST-500","fullName":"Eli Tan Edited","contact":"test@example.invalid","isEligible":true} Location=
GET /api/v1/borrowings/069f072e-5aa1-4d7e-bdf8-0cd8a8437722  => 200 {"id":"069f072e-5aa1-4d7e-bdf8-0cd8a8437722","studentId":"b1a3818f-1f59-400c-aa7a-e4b3d8581752","equipmentId":"624f7551-55c4-413f-a0fd-5701e393b643","borrowedDate":"2026-11-29","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-002","equipmentName":"Laptop"} Location=
```

### PostgreSQL before and after

```text
Before
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "b1a3818f-1f59-400c-aa7a-e4b3d8581752", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "b7099d96-08a0-4e5a-a0d3-9ca62a18a5c4", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "3d7e838f-e89b-4355-91e3-7df7ffa5d3ba", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "a1ad8faf-2d88-4d2f-9e5a-3f616004caeb", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "5044745e-85b6-43de-8eba-9be9ece686f5", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "624f7551-55c4-413f-a0fd-5701e393b643", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "0dc0f403-d62f-4bcb-8c92-becb1666707c", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "a3744305-230a-4e9c-ad76-3974056f653b", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "0acc15f6-52e8-48cc-af70-1c1f1b78b024", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "fa94e5dd-3b83-41cd-9aed-162890509740", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "b5c2cd3c-29cf-4ba6-a924-2f9f4ba29b8f", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "19d95531-6be7-4a56-aa62-194d9af9d847", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 1, "BorrowId": "1affbced-c922-4c0d-ad33-23c8ef72325c", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "2f2fbf38-fa44-4ccb-8445-e835e619d2cc", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 0, "BorrowId": "38abeae7-347b-4f98-89f7-542069575f3b", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
After
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "b1a3818f-1f59-400c-aa7a-e4b3d8581752", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "b7099d96-08a0-4e5a-a0d3-9ca62a18a5c4", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "3d7e838f-e89b-4355-91e3-7df7ffa5d3ba", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "a1ad8faf-2d88-4d2f-9e5a-3f616004caeb", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Eli Tan Edited", "Contact": "test@example.invalid", "Program": null, "PublicId": "b1b10827-5d57-4cf0-916d-98f0f7bd7f5c", "StudentId": "ST-500", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "5044745e-85b6-43de-8eba-9be9ece686f5", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": false}
{"Name": "Laptop", "Type": null, "PublicId": "624f7551-55c4-413f-a0fd-5701e393b643", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": true}
{"Name": "Projector", "Type": null, "PublicId": "0dc0f403-d62f-4bcb-8c92-becb1666707c", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "a3744305-230a-4e9c-ad76-3974056f653b", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "0acc15f6-52e8-48cc-af70-1c1f1b78b024", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "fa94e5dd-3b83-41cd-9aed-162890509740", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "b5c2cd3c-29cf-4ba6-a924-2f9f4ba29b8f", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "069f072e-5aa1-4d7e-bdf8-0cd8a8437722", "StudentId": "ST-100", "BorrowDate": "2026-11-29T01:33:02.737922+08:00", "ReturnDate": "2026-12-01T20:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-002"}
{"Status": 0, "BorrowId": "19d95531-6be7-4a56-aa62-194d9af9d847", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 1, "BorrowId": "1affbced-c922-4c0d-ad33-23c8ef72325c", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "2f2fbf38-fa44-4ccb-8445-e835e619d2cc", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 1, "BorrowId": "38abeae7-347b-4f98-89f7-542069575f3b", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": "2026-11-29T01:33:02.688119+08:00", "EquipmentId": "EQ-001"}
```

## T03 Catalog acceptance

Expected: Persist valid catalog changes and preserve existing borrowing relationships across API restart.
Observed: PASS. HTTP and PostgreSQL assertions passed, including readback after restarting the API.

### HTTP capture

```text
GET /api/v1/students  => 200 [{"id":"bbb4124c-fb51-46d5-98e6-07245306e87d","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true},{"id":"1fe5b826-0b10-440f-a5fd-a68e52c60913","studentNumber":"ST-200","fullName":"Ben Diaz","contact":null,"isEligible":false},{"id":"e06ff0a8-7e76-4034-9394-2d112dac098c","studentNumber":"ST-300","fullName":"Cara Lim","contact":null,"isEligible":true},{"id":"62bf443a-3f00-49e2-8884-6775b8b8c7d3","studentNumber":"ST-400","fullName":"Dani Ong","contact":null,"isEligible":true}] Location=
GET /api/v1/equipment  => 200 [{"id":"3ac0d27f-6444-427d-9d8c-0cae7ddd5b1a","equipmentCode":"EQ-001","name":"Camera","description":null,"isAvailable":false},{"id":"ee1bb3a0-f449-4c3f-b5b9-ffc6dd1ea61b","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true},{"id":"71f37ff9-3c46-4fe5-a05b-ed8e7b6c9ef2","equipmentCode":"EQ-005","name":"Microphone","description":null,"isAvailable":false},{"id":"462d0105-46be-4787-9e4d-c2ef8270220a","equipmentCode":"EQ-003","name":"Projector","description":null,"isAvailable":true},{"id":"5fb3e3bb-95f7-48c3-a2f8-2c19918d1d18","equipmentCode":"EQ-007","name":"Speaker","description":null,"isAvailable":true},{"id":"71d6ce36-11e3-423e-8ca4-56611c325b7b","equipmentCode":"EQ-004","name":"Tablet","description":null,"isAvailable":false},{"id":"1952d50d-4b81-40d8-b20e-eb769d477415","equipmentCode":"EQ-006","name":"Tripod","description":null,"isAvailable":true}] Location=
GET /api/v1/students/bbb4124c-fb51-46d5-98e6-07245306e87d/borrowings  => 200 [{"id":"a20d9560-1dc5-4814-a318-7021eb62a872","studentId":"bbb4124c-fb51-46d5-98e6-07245306e87d","equipmentId":"3ac0d27f-6444-427d-9d8c-0cae7ddd5b1a","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"eb22901d-df63-4585-a25a-3b5383f542ed","studentId":"bbb4124c-fb51-46d5-98e6-07245306e87d","equipmentId":"462d0105-46be-4787-9e4d-c2ef8270220a","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"}] Location=
POST /api/v1/equipment {"name":"Light","equipmentCode":"EQ-008","description":null} => 201 {"id":"4499b779-34d9-45cd-9114-566de6718f5f","equipmentCode":"EQ-008","name":"Light","description":null,"isAvailable":true} Location=http://127.0.0.1:51896/api/v1/equipment/4499b779-34d9-45cd-9114-566de6718f5f
GET /api/v1/equipment/4499b779-34d9-45cd-9114-566de6718f5f  => 200 {"id":"4499b779-34d9-45cd-9114-566de6718f5f","equipmentCode":"EQ-008","name":"Light","description":null,"isAvailable":true} Location=
PUT /api/v1/equipment/4499b779-34d9-45cd-9114-566de6718f5f {"name":"Light Edited","equipmentCode":"EQ-008","description":null} => 200 {"id":"4499b779-34d9-45cd-9114-566de6718f5f","equipmentCode":"EQ-008","name":"Light Edited","description":null,"isAvailable":true} Location=
PUT /api/v1/equipment/3ac0d27f-6444-427d-9d8c-0cae7ddd5b1a {"name":"Camera","equipmentCode":"EQ-001","description":"Updated test description"} => 200 {"id":"3ac0d27f-6444-427d-9d8c-0cae7ddd5b1a","equipmentCode":"EQ-001","name":"Camera","description":"Updated test description","isAvailable":false} Location=
PUT /api/v1/equipment/4499b779-34d9-45cd-9114-566de6718f5f {"name":" ","equipmentCode":"EQ-008","description":null} => 400 {"code":"invalid_request","message":"The identifier and name are required."} Location=
POST /api/v1/equipment {"equipmentCode":" eq-001 ","name":"Duplicate"} => 409 {"code":"duplicate_identifier","message":"That equipment ID is already registered."} Location=
PUT /api/v1/equipment/3ac0d27f-6444-427d-9d8c-0cae7ddd5b1a {"name":"Camera","equipmentCode":"EQ-001","description":null,"isAvailable":true} => 400 {"code":"invalid_request","message":"Check the request fields and their types."} Location=
GET /api/v1/equipment/4499b779-34d9-45cd-9114-566de6718f5f  => 200 {"id":"4499b779-34d9-45cd-9114-566de6718f5f","equipmentCode":"EQ-008","name":"Light Edited","description":null,"isAvailable":true} Location=
GET /api/v1/equipment/3ac0d27f-6444-427d-9d8c-0cae7ddd5b1a  => 200 {"id":"3ac0d27f-6444-427d-9d8c-0cae7ddd5b1a","equipmentCode":"EQ-001","name":"Camera","description":"Updated test description","isAvailable":false} Location=
GET /api/v1/equipment/3ac0d27f-6444-427d-9d8c-0cae7ddd5b1a/borrowings  => 200 [{"id":"a20d9560-1dc5-4814-a318-7021eb62a872","studentId":"bbb4124c-fb51-46d5-98e6-07245306e87d","equipmentId":"3ac0d27f-6444-427d-9d8c-0cae7ddd5b1a","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"}] Location=
```

### PostgreSQL before and after

```text
Before
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "bbb4124c-fb51-46d5-98e6-07245306e87d", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "1fe5b826-0b10-440f-a5fd-a68e52c60913", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "e06ff0a8-7e76-4034-9394-2d112dac098c", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "62bf443a-3f00-49e2-8884-6775b8b8c7d3", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "3ac0d27f-6444-427d-9d8c-0cae7ddd5b1a", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "ee1bb3a0-f449-4c3f-b5b9-ffc6dd1ea61b", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "462d0105-46be-4787-9e4d-c2ef8270220a", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "71d6ce36-11e3-423e-8ca4-56611c325b7b", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "71f37ff9-3c46-4fe5-a05b-ed8e7b6c9ef2", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "1952d50d-4b81-40d8-b20e-eb769d477415", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "5fb3e3bb-95f7-48c3-a2f8-2c19918d1d18", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "1f998d34-551d-4942-aed3-d9f7d926ab61", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 0, "BorrowId": "9abb8899-74aa-41ed-ab0f-bb32b5635ba0", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 0, "BorrowId": "a20d9560-1dc5-4814-a318-7021eb62a872", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 1, "BorrowId": "eb22901d-df63-4585-a25a-3b5383f542ed", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
After
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "bbb4124c-fb51-46d5-98e6-07245306e87d", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "1fe5b826-0b10-440f-a5fd-a68e52c60913", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "e06ff0a8-7e76-4034-9394-2d112dac098c", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "62bf443a-3f00-49e2-8884-6775b8b8c7d3", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "3ac0d27f-6444-427d-9d8c-0cae7ddd5b1a", "Description": "Updated test description", "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "ee1bb3a0-f449-4c3f-b5b9-ffc6dd1ea61b", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "462d0105-46be-4787-9e4d-c2ef8270220a", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "71d6ce36-11e3-423e-8ca4-56611c325b7b", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "71f37ff9-3c46-4fe5-a05b-ed8e7b6c9ef2", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "1952d50d-4b81-40d8-b20e-eb769d477415", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "5fb3e3bb-95f7-48c3-a2f8-2c19918d1d18", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Name": "Light Edited", "Type": null, "PublicId": "4499b779-34d9-45cd-9114-566de6718f5f", "Description": null, "EquipmentId": "EQ-008", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "1f998d34-551d-4942-aed3-d9f7d926ab61", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 0, "BorrowId": "9abb8899-74aa-41ed-ab0f-bb32b5635ba0", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 0, "BorrowId": "a20d9560-1dc5-4814-a318-7021eb62a872", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 1, "BorrowId": "eb22901d-df63-4585-a25a-3b5383f542ed", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
```

## T04 Single issue and return

Observed: PASS. Validation, return and restart checks passed, with unchanged snapshots after rejections.

```text
GET students  => 200 [{"id":"d34a2adf-d54c-4be1-b66e-f816a728216f","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true},{"id":"f5e0131d-473d-4c07-9f16-ee5dedf31593","studentNumber":"ST-200","fullName":"Ben Diaz","contact":null,"isEligible":false},{"id":"70d79604-d707-4b4d-9fc3-023cc26cb562","studentNumber":"ST-300","fullName":"Cara Lim","contact":null,"isEligible":true},{"id":"a7c8c6cc-b4cc-4767-be41-37ca6696dca7","studentNumber":"ST-400","fullName":"Dani Ong","contact":null,"isEligible":true}]
GET equipment  => 200 [{"id":"df077376-654b-47eb-8829-46ebd45db2b0","equipmentCode":"EQ-001","name":"Camera","description":null,"isAvailable":false},{"id":"51720e3b-bf09-4309-afd0-ceea7e6b4822","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true},{"id":"93ec43ae-5d76-465d-92a6-b35fa7997757","equipmentCode":"EQ-005","name":"Microphone","description":null,"isAvailable":false},{"id":"4c0ea2a7-707f-497c-a77f-eec549ba2981","equipmentCode":"EQ-003","name":"Projector","description":null,"isAvailable":true},{"id":"b45540b4-8d76-4cbb-8358-4596f092e19c","equipmentCode":"EQ-007","name":"Speaker","description":null,"isAvailable":true},{"id":"ecd8d151-ad7a-49b5-9eb0-c4671abe022f","equipmentCode":"EQ-004","name":"Tablet","description":null,"isAvailable":false},{"id":"4b019a9d-751e-4bed-b3d7-32f82b10a117","equipmentCode":"EQ-006","name":"Tripod","description":null,"isAvailable":true}]
POST borrowings {"equipmentId":"51720e3b-bf09-4309-afd0-ceea7e6b4822","expectedReturnDate":"2026-12-01","studentId":"a7c8c6cc-b4cc-4767-be41-37ca6696dca7"} => 201 {"id":"c10901fb-a3f9-47a0-ae32-ee3b067d3ba1","studentId":"a7c8c6cc-b4cc-4767-be41-37ca6696dca7","equipmentId":"51720e3b-bf09-4309-afd0-ceea7e6b4822","borrowedDate":"2026-11-29","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-400","studentName":"Dani Ong","equipmentCode":"EQ-002","equipmentName":"Laptop"}
GET borrowings/c10901fb-a3f9-47a0-ae32-ee3b067d3ba1  => 200 {"id":"c10901fb-a3f9-47a0-ae32-ee3b067d3ba1","studentId":"a7c8c6cc-b4cc-4767-be41-37ca6696dca7","equipmentId":"51720e3b-bf09-4309-afd0-ceea7e6b4822","borrowedDate":"2026-11-29","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-400","studentName":"Dani Ong","equipmentCode":"EQ-002","equipmentName":"Laptop"}
POST borrowings {"equipmentId":"4b019a9d-751e-4bed-b3d7-32f82b10a117","expectedReturnDate":"2026-12-01","studentId":"f5e0131d-473d-4c07-9f16-ee5dedf31593"} => 409 {"code":"checkout_conflict","message":"Student is not authorized to borrow equipment."}
POST borrowings {"equipmentId":"df077376-654b-47eb-8829-46ebd45db2b0","expectedReturnDate":"2026-12-01","studentId":"a7c8c6cc-b4cc-4767-be41-37ca6696dca7"} => 409 {"code":"checkout_conflict","message":"Camera is already being borrowed."}
POST borrowings {"equipmentId":"0235c35e-001c-4545-ab62-0d736b1aeee3","expectedReturnDate":"2026-12-01","studentId":"a7c8c6cc-b4cc-4767-be41-37ca6696dca7"} => 404 {"code":"equipment_not_found","message":"Equipment was not found."}
POST borrowings {"equipmentId":"4b019a9d-751e-4bed-b3d7-32f82b10a117","expectedReturnDate":"invalid","studentId":"a7c8c6cc-b4cc-4767-be41-37ca6696dca7"} => 400 {"code":"invalid_request","message":"Check the request fields and their types."}
POST borrowings/c10901fb-a3f9-47a0-ae32-ee3b067d3ba1/return {} => 200 {"id":"c10901fb-a3f9-47a0-ae32-ee3b067d3ba1","studentId":"a7c8c6cc-b4cc-4767-be41-37ca6696dca7","equipmentId":"51720e3b-bf09-4309-afd0-ceea7e6b4822","borrowedDate":"2026-11-29","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-29","status":"Returned","studentNumber":"ST-400","studentName":"Dani Ong","equipmentCode":"EQ-002","equipmentName":"Laptop"}
GET borrowings/c10901fb-a3f9-47a0-ae32-ee3b067d3ba1  => 200 {"id":"c10901fb-a3f9-47a0-ae32-ee3b067d3ba1","studentId":"a7c8c6cc-b4cc-4767-be41-37ca6696dca7","equipmentId":"51720e3b-bf09-4309-afd0-ceea7e6b4822","borrowedDate":"2026-11-29","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-29","status":"Returned","studentNumber":"ST-400","studentName":"Dani Ong","equipmentCode":"EQ-002","equipmentName":"Laptop"}
POST borrowings/c10901fb-a3f9-47a0-ae32-ee3b067d3ba1/return {} => 409 {"code":"return_conflict","message":"This equipment has already been returned."}
GET borrowings/c10901fb-a3f9-47a0-ae32-ee3b067d3ba1  => 200 {"id":"c10901fb-a3f9-47a0-ae32-ee3b067d3ba1","studentId":"a7c8c6cc-b4cc-4767-be41-37ca6696dca7","equipmentId":"51720e3b-bf09-4309-afd0-ceea7e6b4822","borrowedDate":"2026-11-29","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-29","status":"Returned","studentNumber":"ST-400","studentName":"Dani Ong","equipmentCode":"EQ-002","equipmentName":"Laptop"}
GET equipment/51720e3b-bf09-4309-afd0-ceea7e6b4822  => 200 {"id":"51720e3b-bf09-4309-afd0-ceea7e6b4822","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true}
Before
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "d34a2adf-d54c-4be1-b66e-f816a728216f", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "f5e0131d-473d-4c07-9f16-ee5dedf31593", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "70d79604-d707-4b4d-9fc3-023cc26cb562", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "a7c8c6cc-b4cc-4767-be41-37ca6696dca7", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "df077376-654b-47eb-8829-46ebd45db2b0", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "51720e3b-bf09-4309-afd0-ceea7e6b4822", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "4c0ea2a7-707f-497c-a77f-eec549ba2981", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "ecd8d151-ad7a-49b5-9eb0-c4671abe022f", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "93ec43ae-5d76-465d-92a6-b35fa7997757", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "4b019a9d-751e-4bed-b3d7-32f82b10a117", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "b45540b4-8d76-4cbb-8358-4596f092e19c", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "5024ea56-e7f1-42d7-a163-3a32d80bce16", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 0, "BorrowId": "7eab3434-84fd-4218-a810-43032aa27aa4", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 1, "BorrowId": "a31493df-7f3f-4899-9184-a7b24e2d84c2", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "babf55d7-e782-44d7-973a-bf562b028661", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
After
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "d34a2adf-d54c-4be1-b66e-f816a728216f", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "f5e0131d-473d-4c07-9f16-ee5dedf31593", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "70d79604-d707-4b4d-9fc3-023cc26cb562", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "a7c8c6cc-b4cc-4767-be41-37ca6696dca7", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "df077376-654b-47eb-8829-46ebd45db2b0", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "51720e3b-bf09-4309-afd0-ceea7e6b4822", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "4c0ea2a7-707f-497c-a77f-eec549ba2981", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "ecd8d151-ad7a-49b5-9eb0-c4671abe022f", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "93ec43ae-5d76-465d-92a6-b35fa7997757", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "4b019a9d-751e-4bed-b3d7-32f82b10a117", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "b45540b4-8d76-4cbb-8358-4596f092e19c", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "5024ea56-e7f1-42d7-a163-3a32d80bce16", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 0, "BorrowId": "7eab3434-84fd-4218-a810-43032aa27aa4", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 1, "BorrowId": "a31493df-7f3f-4899-9184-a7b24e2d84c2", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "babf55d7-e782-44d7-973a-bf562b028661", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 1, "BorrowId": "c10901fb-a3f9-47a0-ae32-ee3b067d3ba1", "StudentId": "ST-400", "BorrowDate": "2026-11-29T01:35:18.697366+08:00", "ReturnDate": "2026-12-01T20:00:00+08:00", "ReturnedAt": "2026-11-29T01:35:19.087336+08:00", "EquipmentId": "EQ-002"}
```

## T05 success

Observed: PASS. Expected HTTP statuses and independent PostgreSQL assertions passed.

```text
GET students  => 200 [{"id":"727a97d1-63b3-497f-baa4-a58ed1656b3f","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true},{"id":"93722485-6e09-432e-aed5-5e3e43a49789","studentNumber":"ST-200","fullName":"Ben Diaz","contact":null,"isEligible":false},{"id":"a8c8a6d1-e42d-421e-a387-3879c92b1528","studentNumber":"ST-300","fullName":"Cara Lim","contact":null,"isEligible":true},{"id":"ce9f3f25-b8ff-4fe8-a3c6-4ec26755cef6","studentNumber":"ST-400","fullName":"Dani Ong","contact":null,"isEligible":true}]
GET equipment  => 200 [{"id":"ea65fa0f-9cdb-4b93-8904-a9d31fc3b768","equipmentCode":"EQ-001","name":"Camera","description":null,"isAvailable":false},{"id":"dd74c559-6815-4fe9-add4-69342fecc742","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true},{"id":"2b78b9de-5a66-4e16-9306-ac5549faca5c","equipmentCode":"EQ-005","name":"Microphone","description":null,"isAvailable":false},{"id":"989ec4b0-e6a7-4645-afdc-636393187297","equipmentCode":"EQ-003","name":"Projector","description":null,"isAvailable":true},{"id":"bf1b8ebd-07e0-47ab-8e9e-61cafada7447","equipmentCode":"EQ-007","name":"Speaker","description":null,"isAvailable":true},{"id":"62e7ae4d-552a-4f22-8a12-d2c6cba73c98","equipmentCode":"EQ-004","name":"Tablet","description":null,"isAvailable":false},{"id":"bb828ef9-50ca-4ff4-9d49-8fbdc2d8f28a","equipmentCode":"EQ-006","name":"Tripod","description":null,"isAvailable":true}]
POST checkout-requests {"expectedReturnDate":"2026-12-01","equipmentIds":["dd74c559-6815-4fe9-add4-69342fecc742","bb828ef9-50ca-4ff4-9d49-8fbdc2d8f28a"],"studentId":"ce9f3f25-b8ff-4fe8-a3c6-4ec26755cef6"} => 201 {"borrowings":[{"id":"0e82f7a4-7f6b-4cc5-ae57-fa58abde2655","studentId":"ce9f3f25-b8ff-4fe8-a3c6-4ec26755cef6","equipmentId":"dd74c559-6815-4fe9-add4-69342fecc742","borrowedDate":"2026-11-29","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-400","studentName":"Dani Ong","equipmentCode":"EQ-002","equipmentName":"Laptop"},{"id":"0545f39f-0045-4ecf-908d-fa611d2feded","studentId":"ce9f3f25-b8ff-4fe8-a3c6-4ec26755cef6","equipmentId":"bb828ef9-50ca-4ff4-9d49-8fbdc2d8f28a","borrowedDate":"2026-11-29","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-400","studentName":"Dani Ong","equipmentCode":"EQ-006","equipmentName":"Tripod"}]}
Before
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "727a97d1-63b3-497f-baa4-a58ed1656b3f", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "93722485-6e09-432e-aed5-5e3e43a49789", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "a8c8a6d1-e42d-421e-a387-3879c92b1528", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "ce9f3f25-b8ff-4fe8-a3c6-4ec26755cef6", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "ea65fa0f-9cdb-4b93-8904-a9d31fc3b768", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "dd74c559-6815-4fe9-add4-69342fecc742", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "989ec4b0-e6a7-4645-afdc-636393187297", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "62e7ae4d-552a-4f22-8a12-d2c6cba73c98", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "2b78b9de-5a66-4e16-9306-ac5549faca5c", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "bb828ef9-50ca-4ff4-9d49-8fbdc2d8f28a", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "bf1b8ebd-07e0-47ab-8e9e-61cafada7447", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "0d191205-ef7d-46ec-a562-a5d32c49012c", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 0, "BorrowId": "132449d8-d46b-4097-8004-e9ae22e92775", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 0, "BorrowId": "7f130617-ef69-4e1b-ab2d-b8dc4bf26d6f", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 1, "BorrowId": "bbd6c426-f113-4184-883f-394996eb7167", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
After
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "727a97d1-63b3-497f-baa4-a58ed1656b3f", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "93722485-6e09-432e-aed5-5e3e43a49789", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "a8c8a6d1-e42d-421e-a387-3879c92b1528", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "ce9f3f25-b8ff-4fe8-a3c6-4ec26755cef6", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "ea65fa0f-9cdb-4b93-8904-a9d31fc3b768", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "dd74c559-6815-4fe9-add4-69342fecc742", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": true}
{"Name": "Projector", "Type": null, "PublicId": "989ec4b0-e6a7-4645-afdc-636393187297", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "62e7ae4d-552a-4f22-8a12-d2c6cba73c98", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "2b78b9de-5a66-4e16-9306-ac5549faca5c", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "bb828ef9-50ca-4ff4-9d49-8fbdc2d8f28a", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": true}
{"Name": "Speaker", "Type": null, "PublicId": "bf1b8ebd-07e0-47ab-8e9e-61cafada7447", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "0545f39f-0045-4ecf-908d-fa611d2feded", "StudentId": "ST-400", "BorrowDate": "2026-11-29T01:35:26.376505+08:00", "ReturnDate": "2026-12-01T20:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-006"}
{"Status": 0, "BorrowId": "0d191205-ef7d-46ec-a562-a5d32c49012c", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 0, "BorrowId": "0e82f7a4-7f6b-4cc5-ae57-fa58abde2655", "StudentId": "ST-400", "BorrowDate": "2026-11-29T01:35:26.376505+08:00", "ReturnDate": "2026-12-01T20:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-002"}
{"Status": 0, "BorrowId": "132449d8-d46b-4097-8004-e9ae22e92775", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 0, "BorrowId": "7f130617-ef69-4e1b-ab2d-b8dc4bf26d6f", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 1, "BorrowId": "bbd6c426-f113-4184-883f-394996eb7167", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
```

## T05 single_boundary

Observed: PASS. Expected HTTP statuses and independent PostgreSQL assertions passed.

```text
GET students  => 200 [{"id":"da3d5634-4000-4eda-a7ea-a139a2adef00","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true},{"id":"71d4a6e8-101e-4739-b8fa-5f4c36001b22","studentNumber":"ST-200","fullName":"Ben Diaz","contact":null,"isEligible":false},{"id":"a02d1b02-9aa2-4c0b-9782-dddaa8027914","studentNumber":"ST-300","fullName":"Cara Lim","contact":null,"isEligible":true},{"id":"ba605d9e-79db-4bbf-bcab-a10e294006ae","studentNumber":"ST-400","fullName":"Dani Ong","contact":null,"isEligible":true}]
GET equipment  => 200 [{"id":"25942dac-6acb-4ad2-98e1-439664978e0f","equipmentCode":"EQ-001","name":"Camera","description":null,"isAvailable":false},{"id":"0e8f788e-e23b-48da-bd45-4bc6d85f06ab","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true},{"id":"ab03f3c9-afaa-4855-b146-bc3a39a2909e","equipmentCode":"EQ-005","name":"Microphone","description":null,"isAvailable":false},{"id":"17d40184-2332-446e-8eff-92c85b8ddccc","equipmentCode":"EQ-003","name":"Projector","description":null,"isAvailable":true},{"id":"0f13656d-631b-4e2d-b6e4-b480b98ca218","equipmentCode":"EQ-007","name":"Speaker","description":null,"isAvailable":true},{"id":"d9835cd1-d435-40a5-81c1-d100e8b99929","equipmentCode":"EQ-004","name":"Tablet","description":null,"isAvailable":false},{"id":"1558a9eb-52eb-4287-9514-e255d1165d13","equipmentCode":"EQ-006","name":"Tripod","description":null,"isAvailable":true}]
POST borrowings {"equipmentId":"0e8f788e-e23b-48da-bd45-4bc6d85f06ab","expectedReturnDate":"2026-12-01","studentId":"a02d1b02-9aa2-4c0b-9782-dddaa8027914"} => 201 {"id":"3398a35b-466f-474a-a6db-afa955e24d70","studentId":"a02d1b02-9aa2-4c0b-9782-dddaa8027914","equipmentId":"0e8f788e-e23b-48da-bd45-4bc6d85f06ab","borrowedDate":"2026-11-29","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-002","equipmentName":"Laptop"}
Before
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "da3d5634-4000-4eda-a7ea-a139a2adef00", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "71d4a6e8-101e-4739-b8fa-5f4c36001b22", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "a02d1b02-9aa2-4c0b-9782-dddaa8027914", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "ba605d9e-79db-4bbf-bcab-a10e294006ae", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "25942dac-6acb-4ad2-98e1-439664978e0f", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "0e8f788e-e23b-48da-bd45-4bc6d85f06ab", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "17d40184-2332-446e-8eff-92c85b8ddccc", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "d9835cd1-d435-40a5-81c1-d100e8b99929", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "ab03f3c9-afaa-4855-b146-bc3a39a2909e", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "1558a9eb-52eb-4287-9514-e255d1165d13", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "0f13656d-631b-4e2d-b6e4-b480b98ca218", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "20d7f072-04ef-43dc-8c40-b78b26cb7c69", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 1, "BorrowId": "3649dc45-54d0-4293-b561-b3b7349d859d", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "58206320-6763-47cf-8275-06c89453d4b8", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 0, "BorrowId": "ff621a4f-30f2-4a90-aebd-5cfb45d6b4f5", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
After
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "da3d5634-4000-4eda-a7ea-a139a2adef00", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "71d4a6e8-101e-4739-b8fa-5f4c36001b22", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "a02d1b02-9aa2-4c0b-9782-dddaa8027914", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "ba605d9e-79db-4bbf-bcab-a10e294006ae", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "25942dac-6acb-4ad2-98e1-439664978e0f", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "0e8f788e-e23b-48da-bd45-4bc6d85f06ab", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": true}
{"Name": "Projector", "Type": null, "PublicId": "17d40184-2332-446e-8eff-92c85b8ddccc", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "d9835cd1-d435-40a5-81c1-d100e8b99929", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "ab03f3c9-afaa-4855-b146-bc3a39a2909e", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "1558a9eb-52eb-4287-9514-e255d1165d13", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "0f13656d-631b-4e2d-b6e4-b480b98ca218", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "20d7f072-04ef-43dc-8c40-b78b26cb7c69", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 0, "BorrowId": "3398a35b-466f-474a-a6db-afa955e24d70", "StudentId": "ST-300", "BorrowDate": "2026-11-29T01:35:31.381245+08:00", "ReturnDate": "2026-12-01T20:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-002"}
{"Status": 1, "BorrowId": "3649dc45-54d0-4293-b561-b3b7349d859d", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "58206320-6763-47cf-8275-06c89453d4b8", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 0, "BorrowId": "ff621a4f-30f2-4a90-aebd-5cfb45d6b4f5", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
```

## T05 multi_boundary

Observed: PASS. Expected HTTP statuses and independent PostgreSQL assertions passed.

```text
GET students  => 200 [{"id":"ef4694b2-34fc-4849-9b05-8a3532875c5f","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true},{"id":"de24c045-9652-487e-bf3e-1c0039e4f40d","studentNumber":"ST-200","fullName":"Ben Diaz","contact":null,"isEligible":false},{"id":"d73ab9d4-4c71-494f-a9a3-d04690fba865","studentNumber":"ST-300","fullName":"Cara Lim","contact":null,"isEligible":true},{"id":"c43cb2fa-3851-4332-a010-94293a02fd25","studentNumber":"ST-400","fullName":"Dani Ong","contact":null,"isEligible":true}]
GET equipment  => 200 [{"id":"1ed17452-2bd6-45d4-beff-c4914e38b9ec","equipmentCode":"EQ-001","name":"Camera","description":null,"isAvailable":false},{"id":"546be0c0-85d2-469b-8bdd-f0c691c9bed9","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true},{"id":"ff92e454-c0e0-40ca-98c9-eac161db2fd6","equipmentCode":"EQ-005","name":"Microphone","description":null,"isAvailable":false},{"id":"36c099a0-a85d-4535-a38e-db5502b47520","equipmentCode":"EQ-003","name":"Projector","description":null,"isAvailable":true},{"id":"790b6858-27ca-4fdf-aa94-a4d2b4b94443","equipmentCode":"EQ-007","name":"Speaker","description":null,"isAvailable":true},{"id":"4177c74d-597a-4610-a917-cd53cdc693cd","equipmentCode":"EQ-004","name":"Tablet","description":null,"isAvailable":false},{"id":"40714d33-67b2-4486-be55-b7d607e9ad41","equipmentCode":"EQ-006","name":"Tripod","description":null,"isAvailable":true}]
POST checkout-requests {"expectedReturnDate":"2026-12-01","equipmentIds":["546be0c0-85d2-469b-8bdd-f0c691c9bed9","40714d33-67b2-4486-be55-b7d607e9ad41"],"studentId":"ef4694b2-34fc-4849-9b05-8a3532875c5f"} => 201 {"borrowings":[{"id":"3124a282-ec7d-4362-ae78-6aab9865f5e6","studentId":"ef4694b2-34fc-4849-9b05-8a3532875c5f","equipmentId":"546be0c0-85d2-469b-8bdd-f0c691c9bed9","borrowedDate":"2026-11-29","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-002","equipmentName":"Laptop"},{"id":"fe488cf9-e0ad-4a83-8699-7abff58c7323","studentId":"ef4694b2-34fc-4849-9b05-8a3532875c5f","equipmentId":"40714d33-67b2-4486-be55-b7d607e9ad41","borrowedDate":"2026-11-29","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-006","equipmentName":"Tripod"}]}
Before
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "ef4694b2-34fc-4849-9b05-8a3532875c5f", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "de24c045-9652-487e-bf3e-1c0039e4f40d", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "d73ab9d4-4c71-494f-a9a3-d04690fba865", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "c43cb2fa-3851-4332-a010-94293a02fd25", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "1ed17452-2bd6-45d4-beff-c4914e38b9ec", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "546be0c0-85d2-469b-8bdd-f0c691c9bed9", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "36c099a0-a85d-4535-a38e-db5502b47520", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "4177c74d-597a-4610-a917-cd53cdc693cd", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "ff92e454-c0e0-40ca-98c9-eac161db2fd6", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "40714d33-67b2-4486-be55-b7d607e9ad41", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "790b6858-27ca-4fdf-aa94-a4d2b4b94443", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "3ac11a5e-e2ae-4d2a-952a-647a31567a5f", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 0, "BorrowId": "701b267d-ebf4-4693-9022-0bbe939328b3", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 0, "BorrowId": "d42a7bf1-fe7a-4ba7-a830-7415f0d75629", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 1, "BorrowId": "ef9fc3e1-f6ce-4b75-8b1f-f4ffc3e27b78", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
After
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "ef4694b2-34fc-4849-9b05-8a3532875c5f", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "de24c045-9652-487e-bf3e-1c0039e4f40d", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "d73ab9d4-4c71-494f-a9a3-d04690fba865", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "c43cb2fa-3851-4332-a010-94293a02fd25", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "1ed17452-2bd6-45d4-beff-c4914e38b9ec", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "546be0c0-85d2-469b-8bdd-f0c691c9bed9", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": true}
{"Name": "Projector", "Type": null, "PublicId": "36c099a0-a85d-4535-a38e-db5502b47520", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "4177c74d-597a-4610-a917-cd53cdc693cd", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "ff92e454-c0e0-40ca-98c9-eac161db2fd6", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "40714d33-67b2-4486-be55-b7d607e9ad41", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": true}
{"Name": "Speaker", "Type": null, "PublicId": "790b6858-27ca-4fdf-aa94-a4d2b4b94443", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "3124a282-ec7d-4362-ae78-6aab9865f5e6", "StudentId": "ST-100", "BorrowDate": "2026-11-29T01:35:36.433985+08:00", "ReturnDate": "2026-12-01T20:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-002"}
{"Status": 0, "BorrowId": "3ac11a5e-e2ae-4d2a-952a-647a31567a5f", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 0, "BorrowId": "701b267d-ebf4-4693-9022-0bbe939328b3", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 0, "BorrowId": "d42a7bf1-fe7a-4ba7-a830-7415f0d75629", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 1, "BorrowId": "ef9fc3e1-f6ce-4b75-8b1f-f4ffc3e27b78", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "fe488cf9-e0ad-4a83-8699-7abff58c7323", "StudentId": "ST-100", "BorrowDate": "2026-11-29T01:35:36.433985+08:00", "ReturnDate": "2026-12-01T20:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-006"}
```

## T05 limit

Observed: PASS. Expected HTTP statuses and independent PostgreSQL assertions passed.

```text
GET students  => 200 [{"id":"48ad4880-4b04-4038-bcea-7e10abaf9872","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true},{"id":"4663e5ef-e7dc-465b-a9fd-29e6d507b67a","studentNumber":"ST-200","fullName":"Ben Diaz","contact":null,"isEligible":false},{"id":"33894cf7-2fec-47ea-a6d4-4989afebc7db","studentNumber":"ST-300","fullName":"Cara Lim","contact":null,"isEligible":true},{"id":"ea06a671-dc6e-4cbc-9e21-098915b90e36","studentNumber":"ST-400","fullName":"Dani Ong","contact":null,"isEligible":true}]
GET equipment  => 200 [{"id":"c0e1338a-6bd9-448b-b403-3ad76699891a","equipmentCode":"EQ-001","name":"Camera","description":null,"isAvailable":false},{"id":"30866b66-b466-4138-ab9b-5ab93d306de4","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true},{"id":"dbee1f9a-8fc9-4488-bec9-163a0ef48b39","equipmentCode":"EQ-005","name":"Microphone","description":null,"isAvailable":false},{"id":"f55a8d34-5fc1-438f-aba8-790d280f26e6","equipmentCode":"EQ-003","name":"Projector","description":null,"isAvailable":true},{"id":"c4677301-3578-4a70-b57c-d1a50dc81616","equipmentCode":"EQ-007","name":"Speaker","description":null,"isAvailable":true},{"id":"2aa47e94-3a69-4db7-b626-38938de4572f","equipmentCode":"EQ-004","name":"Tablet","description":null,"isAvailable":false},{"id":"e7520b99-bb1f-447c-89ea-b2b75759c76d","equipmentCode":"EQ-006","name":"Tripod","description":null,"isAvailable":true}]
POST checkout-requests {"expectedReturnDate":"2026-12-01","equipmentIds":["30866b66-b466-4138-ab9b-5ab93d306de4","e7520b99-bb1f-447c-89ea-b2b75759c76d"],"studentId":"33894cf7-2fec-47ea-a6d4-4989afebc7db"} => 409 {"code":"checkout_conflict","message":"The student would exceed the limit of three active items."}
Before
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "48ad4880-4b04-4038-bcea-7e10abaf9872", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "4663e5ef-e7dc-465b-a9fd-29e6d507b67a", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "33894cf7-2fec-47ea-a6d4-4989afebc7db", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "ea06a671-dc6e-4cbc-9e21-098915b90e36", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "c0e1338a-6bd9-448b-b403-3ad76699891a", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "30866b66-b466-4138-ab9b-5ab93d306de4", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "f55a8d34-5fc1-438f-aba8-790d280f26e6", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "2aa47e94-3a69-4db7-b626-38938de4572f", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "dbee1f9a-8fc9-4488-bec9-163a0ef48b39", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "e7520b99-bb1f-447c-89ea-b2b75759c76d", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "c4677301-3578-4a70-b57c-d1a50dc81616", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "0569d3b1-bb8f-46e9-8780-d890feb19883", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 1, "BorrowId": "4cea732f-2b49-467b-aac5-c0a389e6bfa6", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "db7365a5-ad22-49be-8bcd-ee7cb9b47856", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 0, "BorrowId": "f265ea1a-8bce-48fe-8abe-e3d811b6a810", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
After
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "48ad4880-4b04-4038-bcea-7e10abaf9872", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "4663e5ef-e7dc-465b-a9fd-29e6d507b67a", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "33894cf7-2fec-47ea-a6d4-4989afebc7db", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "ea06a671-dc6e-4cbc-9e21-098915b90e36", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "c0e1338a-6bd9-448b-b403-3ad76699891a", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "30866b66-b466-4138-ab9b-5ab93d306de4", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "f55a8d34-5fc1-438f-aba8-790d280f26e6", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "2aa47e94-3a69-4db7-b626-38938de4572f", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "dbee1f9a-8fc9-4488-bec9-163a0ef48b39", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "e7520b99-bb1f-447c-89ea-b2b75759c76d", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "c4677301-3578-4a70-b57c-d1a50dc81616", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "0569d3b1-bb8f-46e9-8780-d890feb19883", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 1, "BorrowId": "4cea732f-2b49-467b-aac5-c0a389e6bfa6", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "db7365a5-ad22-49be-8bcd-ee7cb9b47856", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 0, "BorrowId": "f265ea1a-8bce-48fe-8abe-e3d811b6a810", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
```

## T05 invalid

Observed: PASS. Expected HTTP statuses and independent PostgreSQL assertions passed.

```text
GET students  => 200 [{"id":"2efa9504-8c46-4633-b09c-3d0c2884827f","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true},{"id":"df0642ae-07f6-4133-a59f-d2f159e81774","studentNumber":"ST-200","fullName":"Ben Diaz","contact":null,"isEligible":false},{"id":"fa7c4b49-f605-4b1c-bf30-25bdec0e97fd","studentNumber":"ST-300","fullName":"Cara Lim","contact":null,"isEligible":true},{"id":"ae1a5eb7-b0bd-4b73-857d-6db37ae95abc","studentNumber":"ST-400","fullName":"Dani Ong","contact":null,"isEligible":true}]
GET equipment  => 200 [{"id":"0e61664c-b17e-4199-8c62-82be2492737b","equipmentCode":"EQ-001","name":"Camera","description":null,"isAvailable":false},{"id":"a3e4d2e6-c007-4c48-9555-93de6c6b39c3","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true},{"id":"31736726-f2aa-4f5d-9f21-bd21d5e23a9c","equipmentCode":"EQ-005","name":"Microphone","description":null,"isAvailable":false},{"id":"570ee55a-7325-43a3-9298-baa5024afb66","equipmentCode":"EQ-003","name":"Projector","description":null,"isAvailable":true},{"id":"b7b7d9a7-19ba-4e38-a954-fbb009189015","equipmentCode":"EQ-007","name":"Speaker","description":null,"isAvailable":true},{"id":"971aec6b-b679-4a61-81ae-2cc1653198e2","equipmentCode":"EQ-004","name":"Tablet","description":null,"isAvailable":false},{"id":"33583d4c-661e-4f68-9a57-86a503274592","equipmentCode":"EQ-006","name":"Tripod","description":null,"isAvailable":true}]
POST checkout-requests {"expectedReturnDate":"2026-12-01","equipmentIds":["a3e4d2e6-c007-4c48-9555-93de6c6b39c3","a3e4d2e6-c007-4c48-9555-93de6c6b39c3"],"studentId":"ae1a5eb7-b0bd-4b73-857d-6db37ae95abc"} => 400 {"code":"invalid_request","message":"Provide valid, distinct IDs and a future return date. Multi-item checkout needs at least two items."}
POST checkout-requests {"expectedReturnDate":"2026-12-01","equipmentIds":["a3e4d2e6-c007-4c48-9555-93de6c6b39c3"],"studentId":"ae1a5eb7-b0bd-4b73-857d-6db37ae95abc"} => 400 {"code":"invalid_request","message":"Provide valid, distinct IDs and a future return date. Multi-item checkout needs at least two items."}
POST checkout-requests {"expectedReturnDate":"2026-12-01","equipmentIds":["0e61664c-b17e-4199-8c62-82be2492737b","a3e4d2e6-c007-4c48-9555-93de6c6b39c3"],"studentId":"ae1a5eb7-b0bd-4b73-857d-6db37ae95abc"} => 409 {"code":"checkout_conflict","message":"Camera is already being borrowed."}
POST checkout-requests {"expectedReturnDate":"2026-12-01","equipmentIds":["a3e4d2e6-c007-4c48-9555-93de6c6b39c3","33583d4c-661e-4f68-9a57-86a503274592"],"studentId":"df0642ae-07f6-4133-a59f-d2f159e81774"} => 409 {"code":"checkout_conflict","message":"Student is not authorized to borrow equipment."}
POST checkout-requests {"expectedReturnDate":"2026-12-01","equipmentIds":["a3e4d2e6-c007-4c48-9555-93de6c6b39c3","fc24795d-bfa5-4054-b4b4-c2ca63572b3e"],"studentId":"ae1a5eb7-b0bd-4b73-857d-6db37ae95abc"} => 404 {"code":"equipment_not_found","message":"Equipment was not found."}
POST checkout-requests {"expectedReturnDate":"invalid","equipmentIds":["a3e4d2e6-c007-4c48-9555-93de6c6b39c3","33583d4c-661e-4f68-9a57-86a503274592"],"studentId":"ae1a5eb7-b0bd-4b73-857d-6db37ae95abc"} => 400 {"code":"invalid_request","message":"Check the request fields and their types."}
Before
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "2efa9504-8c46-4633-b09c-3d0c2884827f", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "df0642ae-07f6-4133-a59f-d2f159e81774", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "fa7c4b49-f605-4b1c-bf30-25bdec0e97fd", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "ae1a5eb7-b0bd-4b73-857d-6db37ae95abc", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "0e61664c-b17e-4199-8c62-82be2492737b", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "a3e4d2e6-c007-4c48-9555-93de6c6b39c3", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "570ee55a-7325-43a3-9298-baa5024afb66", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "971aec6b-b679-4a61-81ae-2cc1653198e2", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "31736726-f2aa-4f5d-9f21-bd21d5e23a9c", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "33583d4c-661e-4f68-9a57-86a503274592", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "b7b7d9a7-19ba-4e38-a954-fbb009189015", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "2354e810-1b99-428e-8da6-0e45dafcf3ae", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 1, "BorrowId": "33f3df7d-a28e-48fb-ae59-5b7e56e1e47a", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "7c8bd18f-c9ba-4810-ba02-1f29c2edc86f", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 0, "BorrowId": "bf44b8d8-ee14-410a-aae8-433ad6b8677a", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
After
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "2efa9504-8c46-4633-b09c-3d0c2884827f", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "df0642ae-07f6-4133-a59f-d2f159e81774", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "fa7c4b49-f605-4b1c-bf30-25bdec0e97fd", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "ae1a5eb7-b0bd-4b73-857d-6db37ae95abc", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "0e61664c-b17e-4199-8c62-82be2492737b", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "a3e4d2e6-c007-4c48-9555-93de6c6b39c3", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "570ee55a-7325-43a3-9298-baa5024afb66", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "971aec6b-b679-4a61-81ae-2cc1653198e2", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "31736726-f2aa-4f5d-9f21-bd21d5e23a9c", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "33583d4c-661e-4f68-9a57-86a503274592", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "b7b7d9a7-19ba-4e38-a954-fbb009189015", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "2354e810-1b99-428e-8da6-0e45dafcf3ae", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 1, "BorrowId": "33f3df7d-a28e-48fb-ae59-5b7e56e1e47a", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "7c8bd18f-c9ba-4810-ba02-1f29c2edc86f", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 0, "BorrowId": "bf44b8d8-ee14-410a-aae8-433ad6b8677a", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
```

## T05 fault

Observed: PASS. Expected HTTP statuses and independent PostgreSQL assertions passed.

```text
GET students  => 200 [{"id":"5def4489-68b8-4cd4-8792-6dafec017e54","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true},{"id":"51c84f76-e499-40b5-baa7-fbec36c7d974","studentNumber":"ST-200","fullName":"Ben Diaz","contact":null,"isEligible":false},{"id":"ba6e4ada-f76f-4514-bd2d-1633d67f6ff9","studentNumber":"ST-300","fullName":"Cara Lim","contact":null,"isEligible":true},{"id":"48200a9d-8710-4833-9e33-c5861045a4e7","studentNumber":"ST-400","fullName":"Dani Ong","contact":null,"isEligible":true}]
GET equipment  => 200 [{"id":"106c343d-6b48-40c3-9857-66c11ebb87d8","equipmentCode":"EQ-001","name":"Camera","description":null,"isAvailable":false},{"id":"258896d7-b4df-4f4b-b597-95da7b739db0","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true},{"id":"7d4b4ad4-e4ed-4603-b2fb-a06783fc18c9","equipmentCode":"EQ-005","name":"Microphone","description":null,"isAvailable":false},{"id":"0a42a147-1c44-44ea-b181-3645633ba14b","equipmentCode":"EQ-003","name":"Projector","description":null,"isAvailable":true},{"id":"d0be6e98-89cd-4320-9f42-f8b0741c1420","equipmentCode":"EQ-007","name":"Speaker","description":null,"isAvailable":true},{"id":"55e935c6-a0f7-46be-9e4c-83a703f595d1","equipmentCode":"EQ-004","name":"Tablet","description":null,"isAvailable":false},{"id":"f43cfb0a-b1d9-47fe-b49c-a1a92477a1ae","equipmentCode":"EQ-006","name":"Tripod","description":null,"isAvailable":true}]
POST checkout-requests {"expectedReturnDate":"2026-12-01","equipmentIds":["258896d7-b4df-4f4b-b597-95da7b739db0","f43cfb0a-b1d9-47fe-b49c-a1a92477a1ae"],"studentId":"48200a9d-8710-4833-9e33-c5861045a4e7"} => 500 {"code":"server_error","message":"The API could not complete the request."}
API log confirmed the deferred trigger raised Lab 5 deliberate commit failure.
Before
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "5def4489-68b8-4cd4-8792-6dafec017e54", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "51c84f76-e499-40b5-baa7-fbec36c7d974", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "ba6e4ada-f76f-4514-bd2d-1633d67f6ff9", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "48200a9d-8710-4833-9e33-c5861045a4e7", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "106c343d-6b48-40c3-9857-66c11ebb87d8", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "258896d7-b4df-4f4b-b597-95da7b739db0", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "0a42a147-1c44-44ea-b181-3645633ba14b", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "55e935c6-a0f7-46be-9e4c-83a703f595d1", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "7d4b4ad4-e4ed-4603-b2fb-a06783fc18c9", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "f43cfb0a-b1d9-47fe-b49c-a1a92477a1ae", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "d0be6e98-89cd-4320-9f42-f8b0741c1420", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "2f03cbea-477a-4722-8985-4013e671dc12", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 1, "BorrowId": "4aa9939a-b65e-4134-8f60-a2682ec7bd63", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "7adb3a6d-0650-4b38-88f6-def1c5dd1712", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 0, "BorrowId": "a579fc62-6937-4df1-ac16-bf8cff2a6833", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
After
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "5def4489-68b8-4cd4-8792-6dafec017e54", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "51c84f76-e499-40b5-baa7-fbec36c7d974", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "ba6e4ada-f76f-4514-bd2d-1633d67f6ff9", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "48200a9d-8710-4833-9e33-c5861045a4e7", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "106c343d-6b48-40c3-9857-66c11ebb87d8", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "258896d7-b4df-4f4b-b597-95da7b739db0", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "0a42a147-1c44-44ea-b181-3645633ba14b", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "55e935c6-a0f7-46be-9e4c-83a703f595d1", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "7d4b4ad4-e4ed-4603-b2fb-a06783fc18c9", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "f43cfb0a-b1d9-47fe-b49c-a1a92477a1ae", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "d0be6e98-89cd-4320-9f42-f8b0741c1420", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 0, "BorrowId": "2f03cbea-477a-4722-8985-4013e671dc12", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
{"Status": 1, "BorrowId": "4aa9939a-b65e-4134-8f60-a2682ec7bd63", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "7adb3a6d-0650-4b38-88f6-def1c5dd1712", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 0, "BorrowId": "a579fc62-6937-4df1-ac16-bf8cff2a6833", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
```

## T06 Histories and queries

Observed: PASS. Histories, filters, search, order, reset, empty and invalid results passed. Database snapshot unchanged.

```text
GET students  => 200 [{"id":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","studentNumber":"ST-100","fullName":"Ada Cruz","contact":null,"isEligible":true},{"id":"ee581881-10c1-4f00-b9b7-ed9744b05a67","studentNumber":"ST-200","fullName":"Ben Diaz","contact":null,"isEligible":false},{"id":"ed87e202-ad8c-468b-850f-23be8a7538ca","studentNumber":"ST-300","fullName":"Cara Lim","contact":null,"isEligible":true},{"id":"9696dc5d-2de8-4d3e-9c81-4db666a5185c","studentNumber":"ST-400","fullName":"Dani Ong","contact":null,"isEligible":true}]
GET equipment  => 200 [{"id":"b1548bec-dfe2-4025-b6db-c14232b76dc2","equipmentCode":"EQ-001","name":"Camera","description":null,"isAvailable":false},{"id":"6a2d543d-09f6-4a32-b87b-12306c8075b6","equipmentCode":"EQ-002","name":"Laptop","description":null,"isAvailable":true},{"id":"d35bb1d5-ed99-4dc8-b644-37bc12f281a1","equipmentCode":"EQ-005","name":"Microphone","description":null,"isAvailable":false},{"id":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","equipmentCode":"EQ-003","name":"Projector","description":null,"isAvailable":true},{"id":"6b84fb2f-2c03-4311-9d9d-43f2f66133d4","equipmentCode":"EQ-007","name":"Speaker","description":null,"isAvailable":true},{"id":"05b43fdc-c54d-4c7a-b612-0078adbf2f31","equipmentCode":"EQ-004","name":"Tablet","description":null,"isAvailable":false},{"id":"8d9f557a-0a04-4e4e-a8b2-7b2069b5afe1","equipmentCode":"EQ-006","name":"Tripod","description":null,"isAvailable":true}]
GET students/7c93742a-b9df-4ee6-be29-9a98a8a200ba/borrowings  => 200 [{"id":"2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"b1548bec-dfe2-4025-b6db-c14232b76dc2","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"}]
GET students/9696dc5d-2de8-4d3e-9c81-4db666a5185c/borrowings  => 200 []
GET equipment/b1548bec-dfe2-4025-b6db-c14232b76dc2/borrowings  => 200 [{"id":"2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"b1548bec-dfe2-4025-b6db-c14232b76dc2","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"}]
GET equipment/9d78763c-9d0b-4dfb-a4b6-79d38f33ece5/borrowings  => 200 [{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"}]
GET students/27605c69-47f6-4bb5-9252-074c81179332/borrowings  => 404 {"code":"student_not_found","message":"Student was not found."}
GET equipment/2720df60-b01d-43d2-80e9-a27c5859e8c0/borrowings  => 404 {"code":"equipment_not_found","message":"Equipment was not found."}
GET borrowings?search=aDa  => 200 [{"id":"2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"b1548bec-dfe2-4025-b6db-c14232b76dc2","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"}]
GET borrowings?search=st-100  => 200 [{"id":"2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"b1548bec-dfe2-4025-b6db-c14232b76dc2","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"}]
GET borrowings?search=pRoJ  => 200 [{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"}]
GET borrowings?status=All  => 200 [{"id":"2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"b1548bec-dfe2-4025-b6db-c14232b76dc2","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"},{"id":"cea5fd18-6520-46f7-ad57-6c7fecc0da4f","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"d35bb1d5-ed99-4dc8-b644-37bc12f281a1","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-005","equipmentName":"Microphone"},{"id":"fabb9f6e-da06-4121-8aa0-b601f61f8163","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"05b43fdc-c54d-4c7a-b612-0078adbf2f31","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-004","equipmentName":"Tablet"}]
GET borrowings?status=Active  => 200 [{"id":"2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"b1548bec-dfe2-4025-b6db-c14232b76dc2","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"cea5fd18-6520-46f7-ad57-6c7fecc0da4f","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"d35bb1d5-ed99-4dc8-b644-37bc12f281a1","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-005","equipmentName":"Microphone"},{"id":"fabb9f6e-da06-4121-8aa0-b601f61f8163","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"05b43fdc-c54d-4c7a-b612-0078adbf2f31","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-004","equipmentName":"Tablet"}]
GET borrowings?status=Returned  => 200 [{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"}]
GET borrowings?sort=borrowedDate&direction=asc  => 200 [{"id":"2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"b1548bec-dfe2-4025-b6db-c14232b76dc2","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"},{"id":"cea5fd18-6520-46f7-ad57-6c7fecc0da4f","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"d35bb1d5-ed99-4dc8-b644-37bc12f281a1","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-005","equipmentName":"Microphone"},{"id":"fabb9f6e-da06-4121-8aa0-b601f61f8163","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"05b43fdc-c54d-4c7a-b612-0078adbf2f31","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-004","equipmentName":"Tablet"}]
GET borrowings?sort=borrowedDate&direction=desc  => 200 [{"id":"cea5fd18-6520-46f7-ad57-6c7fecc0da4f","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"d35bb1d5-ed99-4dc8-b644-37bc12f281a1","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-005","equipmentName":"Microphone"},{"id":"fabb9f6e-da06-4121-8aa0-b601f61f8163","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"05b43fdc-c54d-4c7a-b612-0078adbf2f31","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-004","equipmentName":"Tablet"},{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"},{"id":"2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"b1548bec-dfe2-4025-b6db-c14232b76dc2","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"}]
GET borrowings?sort=expectedReturnDate&direction=asc  => 200 [{"id":"2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"b1548bec-dfe2-4025-b6db-c14232b76dc2","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"},{"id":"cea5fd18-6520-46f7-ad57-6c7fecc0da4f","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"d35bb1d5-ed99-4dc8-b644-37bc12f281a1","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-005","equipmentName":"Microphone"},{"id":"fabb9f6e-da06-4121-8aa0-b601f61f8163","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"05b43fdc-c54d-4c7a-b612-0078adbf2f31","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-004","equipmentName":"Tablet"}]
GET borrowings?sort=expectedReturnDate&direction=desc  => 200 [{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"},{"id":"cea5fd18-6520-46f7-ad57-6c7fecc0da4f","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"d35bb1d5-ed99-4dc8-b644-37bc12f281a1","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-005","equipmentName":"Microphone"},{"id":"fabb9f6e-da06-4121-8aa0-b601f61f8163","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"05b43fdc-c54d-4c7a-b612-0078adbf2f31","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-004","equipmentName":"Tablet"},{"id":"2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"b1548bec-dfe2-4025-b6db-c14232b76dc2","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"}]
GET borrowings?status=Returned&search=AdA&sort=expectedReturnDate&direction=desc  => 200 [{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"}]
GET borrowings  => 200 [{"id":"2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"b1548bec-dfe2-4025-b6db-c14232b76dc2","borrowedDate":"2026-11-20","expectedReturnDate":"2026-11-28","returnedDate":null,"status":"Active","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-001","equipmentName":"Camera"},{"id":"09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2","studentId":"7c93742a-b9df-4ee6-be29-9a98a8a200ba","equipmentId":"9d78763c-9d0b-4dfb-a4b6-79d38f33ece5","borrowedDate":"2026-11-21","expectedReturnDate":"2026-12-01","returnedDate":"2026-11-27","status":"Returned","studentNumber":"ST-100","studentName":"Ada Cruz","equipmentCode":"EQ-003","equipmentName":"Projector"},{"id":"cea5fd18-6520-46f7-ad57-6c7fecc0da4f","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"d35bb1d5-ed99-4dc8-b644-37bc12f281a1","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-005","equipmentName":"Microphone"},{"id":"fabb9f6e-da06-4121-8aa0-b601f61f8163","studentId":"ed87e202-ad8c-468b-850f-23be8a7538ca","equipmentId":"05b43fdc-c54d-4c7a-b612-0078adbf2f31","borrowedDate":"2026-11-22","expectedReturnDate":"2026-12-01","returnedDate":null,"status":"Active","studentNumber":"ST-300","studentName":"Cara Lim","equipmentCode":"EQ-004","equipmentName":"Tablet"}]
GET borrowings?search=nomatch  => 200 []
GET borrowings?status=bad  => 400 {"code":"invalid_query","message":"Check the search, status, sort and direction filters."}
Before
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "7c93742a-b9df-4ee6-be29-9a98a8a200ba", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "ee581881-10c1-4f00-b9b7-ed9744b05a67", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "ed87e202-ad8c-468b-850f-23be8a7538ca", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "9696dc5d-2de8-4d3e-9c81-4db666a5185c", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "b1548bec-dfe2-4025-b6db-c14232b76dc2", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "6a2d543d-09f6-4a32-b87b-12306c8075b6", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "9d78763c-9d0b-4dfb-a4b6-79d38f33ece5", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "05b43fdc-c54d-4c7a-b612-0078adbf2f31", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "d35bb1d5-ed99-4dc8-b644-37bc12f281a1", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "8d9f557a-0a04-4e4e-a8b2-7b2069b5afe1", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "6b84fb2f-2c03-4311-9d9d-43f2f66133d4", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 1, "BorrowId": "09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 0, "BorrowId": "cea5fd18-6520-46f7-ad57-6c7fecc0da4f", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 0, "BorrowId": "fabb9f6e-da06-4121-8aa0-b601f61f8163", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
After
{"Name": "Ada Cruz", "Contact": null, "Program": null, "PublicId": "7c93742a-b9df-4ee6-be29-9a98a8a200ba", "StudentId": "ST-100", "IsAuthorized": true}
{"Name": "Ben Diaz", "Contact": null, "Program": null, "PublicId": "ee581881-10c1-4f00-b9b7-ed9744b05a67", "StudentId": "ST-200", "IsAuthorized": false}
{"Name": "Cara Lim", "Contact": null, "Program": null, "PublicId": "ed87e202-ad8c-468b-850f-23be8a7538ca", "StudentId": "ST-300", "IsAuthorized": true}
{"Name": "Dani Ong", "Contact": null, "Program": null, "PublicId": "9696dc5d-2de8-4d3e-9c81-4db666a5185c", "StudentId": "ST-400", "IsAuthorized": true}
{"Name": "Camera", "Type": null, "PublicId": "b1548bec-dfe2-4025-b6db-c14232b76dc2", "Description": null, "EquipmentId": "EQ-001", "IsActivelyBorrowed": true}
{"Name": "Laptop", "Type": null, "PublicId": "6a2d543d-09f6-4a32-b87b-12306c8075b6", "Description": null, "EquipmentId": "EQ-002", "IsActivelyBorrowed": false}
{"Name": "Projector", "Type": null, "PublicId": "9d78763c-9d0b-4dfb-a4b6-79d38f33ece5", "Description": null, "EquipmentId": "EQ-003", "IsActivelyBorrowed": false}
{"Name": "Tablet", "Type": null, "PublicId": "05b43fdc-c54d-4c7a-b612-0078adbf2f31", "Description": null, "EquipmentId": "EQ-004", "IsActivelyBorrowed": true}
{"Name": "Microphone", "Type": null, "PublicId": "d35bb1d5-ed99-4dc8-b644-37bc12f281a1", "Description": null, "EquipmentId": "EQ-005", "IsActivelyBorrowed": true}
{"Name": "Tripod", "Type": null, "PublicId": "8d9f557a-0a04-4e4e-a8b2-7b2069b5afe1", "Description": null, "EquipmentId": "EQ-006", "IsActivelyBorrowed": false}
{"Name": "Speaker", "Type": null, "PublicId": "6b84fb2f-2c03-4311-9d9d-43f2f66133d4", "Description": null, "EquipmentId": "EQ-007", "IsActivelyBorrowed": false}
{"Status": 1, "BorrowId": "09eb693b-afcb-4bbe-abb3-8c89a0e8d8a2", "StudentId": "ST-100", "BorrowDate": "2026-11-21T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": "2026-11-27T12:00:00+08:00", "EquipmentId": "EQ-003"}
{"Status": 0, "BorrowId": "2f32edfc-e3cb-4f4b-b987-a8ca97b5aec3", "StudentId": "ST-100", "BorrowDate": "2026-11-20T12:00:00+08:00", "ReturnDate": "2026-11-28T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-001"}
{"Status": 0, "BorrowId": "cea5fd18-6520-46f7-ad57-6c7fecc0da4f", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-005"}
{"Status": 0, "BorrowId": "fabb9f6e-da06-4121-8aa0-b601f61f8163", "StudentId": "ST-300", "BorrowDate": "2026-11-22T12:00:00+08:00", "ReturnDate": "2026-12-01T12:00:00+08:00", "ReturnedAt": null, "EquipmentId": "EQ-004"}
```

## Desktop and failure evidence status

- T07 partial. Live Avalonia borrowing and return passed against an earlier disposable dataset, as recorded in [progress](lab5-progress.md). The live retest below covers those workflows through the production HTTP adapter. Visual confirmation of these additional workflows remains open.
- T08 partial. The desktop adapter distinguished simulated transport failure from HTTP 500. The API returned safe JSON during a live disposable database fault, and T04 verified persistence after API restart. The live retest below verifies the actual adapter messages and database recovery. The rendered Avalonia failure screens and lost commit acknowledgement remain unverified.

## Traceability

Implementation paths below are relative to EquipmentBorrowing/src/WebApplication1/Controllers. API evidence above is grouped by test ID.

| Use case | Rules | API | Implementation | Test evidence |
|---|---|---|---|---|
| UC-01 | BR-05–07,10,18–19 | 01 | CatalogController.ListEquipment | T01, T07 |
| UC-02 | BR-10,18–19 | 01 | CatalogController.ListEquipment | T01, T07 |
| UC-03 | BR-08–11,14–16,18–19 | 10,13 | BorrowingsController.Borrow and GetBorrowing | T04, T07 |
| UC-04 | BR-14,18–19 | 14 | BorrowingsController.ListBorrowings | T01, T06, T07 |
| UC-05 | BR-10,13–16,18–19 | 12,13 | BorrowingsController.Return and GetBorrowing | T04, T07 |
| UC-06 | BR-08–12,14–16,18–19 | 11 | BorrowingsController.CheckoutMultiple | T05, T07 |
| UC-07 | BR-14,18–19 | 02,03,15 | CatalogController.ListStudents and GetStudent, BorrowingsController.StudentHistory | T01, T06, T07 |
| UC-08 | BR-14,18–19 | 01,07,16 | CatalogController.ListEquipment and GetEquipment, BorrowingsController.EquipmentHistory | T01, T06, T07 |
| UC-09 | BR-17–19 | 14 | BorrowingsController.ListBorrowings | T06, T07 |
| UC-12 | BR-01–02,16,18–19 | 04 | CatalogController.CreateStudent | T02, T07 |
| UC-13 | BR-01–03,14,16,18–19 | 02,03,05 | CatalogController.ListStudents, GetStudent and UpdateStudent | T02, T07 |
| UC-14 | BR-04,08,13–14,18–19 | 02,03,06 | CatalogController.ListStudents, GetStudent and SetEligibility | T02, T07 |
| UC-15 | BR-05–06,10,16,18–19 | 08 | CatalogController.CreateEquipment | T03, T07 |
| UC-16 | BR-05–07,10,14,16,18–19 | 01,07,09 | CatalogController.ListEquipment, GetEquipment and UpdateEquipment | T03, T07 |

## Live HTTP adapter and recovery retest

Used the production Avalonia HTTP adapter in a temporary console harness against the instructor-seeded PostgreSQL database. The harness exercises the same HTTP operations as the desktop application. Visual UI evidence remains limited to the earlier borrowing and return demonstration.

```text
Live desktop adapter: create, edit, borrow, return, both histories and external update refresh passed.
Could not connect to the API. Check that it is running.
GET /api/v1/students => 500 {"code":"server_error","message":"The API could not complete the request."}
The API returned a server error. Try refreshing later.
Recovery: HTTP 200 and the external edit and return persisted.
Independent PostgreSQL readback: External edit|f|1|t
```
