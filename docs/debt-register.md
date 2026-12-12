# ShopLite Technical Debt Register

Risk = Impact (1–3) × Likelihood of change (1–3).

Tags: S2 = backend refactor; S3 = frontend refactor.

| ID | Smell | Location | Risk | Tag | Status |
|---|---|---|---:|---|---|
| D-01 | Long method | OrdersController.Checkout | 9 | S2 | Open |
| D-02 | Duplicate block | Subtotal loop in Details and Checkout | 6 | S2 | Open |
| D-03 | Magic number | Tax and order status values | 6 | S2 | Open |
| D-04 | Tight coupling | Direct SmtpMailer construction | 6 | S2 | Open |
| D-05 | Feature envy | Totals calculated from order.Lines | 4 | S2 | Open |
| D-06 | Tight coupling | Hard-coded API URL | 6 | S3 | Open |
| D-07 | Duplicate block | statusLabel and formatTotal | 4 | S3 | Open |
| D-08 | Magic number | 500 threshold and status values | 3 | S3 | Open |

## Evidence

Verify each location and line number against the source before accepting it. The risk values above are teaching examples; learners should justify their own impact and likelihood ratings.
