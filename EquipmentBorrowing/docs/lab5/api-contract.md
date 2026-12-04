# API contract

Base path: `/api/v1`. Machine-readable contract: `GET /openapi/v1.json`. Request and response fields are camelCase JSON. Dates are ISO local calendar dates. Treat IDs as opaque values. Error body: `{code, message}`.

| ID | Method | Route | Body schema | Status | Response schema | Rejections |
|---|---|---|---|---|---|---|
| API-01 | GET | `/equipment` | - | 200 | Equipment[] | 400, 500 |
| API-02 | GET | `/students` | - | 200 | Student[] | 400, 500 |
| API-03 | GET | `/students/{id}` | - | 200 | Student | 400, 404, 500 |
| API-04 | POST | `/students` | StudentInput | 201 | Student | 400, 409, 500 |
| API-05 | PUT | `/students/{id}` | StudentInput | 200 | Student | 400, 404, 409, 500 |
| API-06 | PATCH | `/students/{id}/eligibility` | EligibilityInput | 200 | Student | 400, 404, 409, 500 |
| API-07 | GET | `/equipment/{id}` | - | 200 | Equipment | 400, 404, 500 |
| API-08 | POST | `/equipment` | EquipmentInput | 201 | Equipment | 400, 409, 500 |
| API-09 | PUT | `/equipment/{id}` | EquipmentInput | 200 | Equipment | 400, 404, 409, 500 |
| API-10 | POST | `/borrowings` | IssueInput | 201 | Borrowing | 400, 404, 409, 500 |
| API-11 | POST | `/checkout-requests` | CheckoutInput | 201 | Checkout | 400, 404, 409, 500 |
| API-12 | POST | `/borrowings/{id}/return` | ReturnInput | 200 | Borrowing | 400, 404, 409, 500 |
| API-13 | GET | `/borrowings/{id}` | - | 200 | Borrowing | 400, 404, 500 |
| API-14 | GET | `/borrowings` | - | 200 | Borrowing[] | 400, 500 |
| API-15 | GET | `/students/{id}/borrowings` | - | 200 | Borrowing[] | 400, 404, 500 |
| API-16 | GET | `/equipment/{id}/borrowings` | - | 200 | Borrowing[] | 400, 404, 500 |

Students and equipment return empty arrays when appropriate. Borrowing lists and histories include related display data. Student search uses name or number. Borrowing search covers student name, student number and equipment name. Its default is All, borrowedDate, asc, with stable ID tie-break. A redirect or retry is not used for an unknown commit outcome. Refresh and verify persisted state before trying again.
