# Inspection Report: ShopLite (Session 1)

Branch: s1-inspection
Reviewer: <your name>
Date: <inspection date>

## Scope
- Backend: src/ShopLite.Web 
- Client: client/shoplite-client
- Read-only review; production files unchanged

## Metrics snapshot (copy from Code Metrics Results)
| Member          | MI    | CC    | Lines   |
|-----------------|-------|-------|---------|
| Orders.Checkout |  52   | 7  | <lines> |
| Orders.Details  |  62   | 3  | <lines> |

## Verified findings

Eight items, D-01 to D-08, recorded in `docs/debt-register.md`.

| ID | Finding | Risk | Tag |
|---|---|---:|---|
| D-01 | Long method – Checkout | 9 | S2 |
| D-02 | Duplicate block – subtotal calculation | 6 | S2 |
| D-03 | Magic number – tax and status values | 6 | S2 |
| D-04 | Tight coupling – direct SmtpMailer construction | 6 | S2 |
| D-05 | Feature envy – order total calculation | 4 | S2 |
| D-06 | Tight coupling – repeated API base URL | 6 | S3 |
| D-07 | Duplicate block – statusLabel and formatTotal | 4 | S3 |
| D-08 | Magic number – threshold and status values | 3 | S3 |

**High risk (6 to 9):** D-01, D-02, D-03, D-04, D-06.

## Rejected AI claims
| ID   | Claim                     | Reason rejected       |
|------|---------------------------|-----------------------|
| R-01 | SQL injection in Details  | LINQ uses parameters  |
| R-02 | HttpClient call leaks     | Observable completes  |

## Hand-off
- Session 2 (backend): D-01 to D-05, tag S2
- Session 3 (client): D-06 to D-08, tag S3
