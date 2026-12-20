# ShopLite Technical Debt Register

Risk = Impact (1–3) × Likelihood of change (1–3).

Tags: S2 = backend refactor, S3 = frontend refactor.

| ID | Smell | Location | Risk | Tag | Status |
|---|---|---|---:|---|---|
| D-01 | Long method | Checkout | 9 | S2 | Done |
| D-02 | Duplicate block | subtotal x2 | 6 | S2 | Done |
| D-03 | Magic number | tax, status | 6 | S2 | Done |
| D-04 | Tight coupling | SmtpMailer | 6 | S2 | Done |
| D-05 | Feature envy | order total | 4 | S2 | Done |
| D-06 | Tight coupling | client URL | 6 | S3 | Done |
| D-07 | Duplicate block | list helper | 4 | S3 | Done |
| D-08 | Magic number | 500, status | 3 | S3 | Done |
| D-09 | Duplicate block | OrdersApiController.cs , line 37-40 | 3 | S3 | Open |


## Evidence (file and code location from the verified review)

- **D-01:** `OrdersController.cs` — Checkout method; six responsibilities; Impact 3 × Likelihood 3.
- **D-02:** `OrdersController.cs` — duplicated subtotal calculation loop in two actions.
- **D-03:** `OrdersController.cs` — hard-coded values `0.08m`, `1.08m`, `0.1m`, `2`, and `3`.
- **D-04:** `OrdersController.cs` — direct construction using `new SmtpMailer(host)`.
- **D-05:** `OrdersController.cs` — calculating totals by iterating through `order.Lines`.
- **D-06:** `order-list.component.ts` and `product-list.component.ts` — repeated `HttpClient` API base URL.
- **D-07:** `order-list.component.ts` and `product-list.component.ts` — duplicated `statusLabel()` and `formatTotal()` helpers.
- **D-08:** `order-list.component.ts` and `product-list.component.ts` — hard-coded threshold `500` and status values `1`, `2`, and `3`.
- **D-09:** `OrdersApiController.cs` and `OrdersController.cs` — duplicated subtotal, discount and tax calculations.