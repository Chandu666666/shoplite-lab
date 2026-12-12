# ShopLite Technical Debt Register

| ID | Smell | Location | Risk | Tag | Status |
|---|---|---|---:|---|---|
| D-01 | Long method – Checkout | `src/ShopLite.Web/Controllers/OrdersController.cs` | 9 | S2 | Open |
| D-02 | Duplicate block – subtotal calculation in Details and Checkout | `src/ShopLite.Web/Controllers/OrdersController.cs` | 6 | S2 | Open |
| D-03 | Magic number – tax and order status values | `src/ShopLite.Web/Controllers/OrdersController.cs` | 6 | S2 | Open |
| D-04 | Tight coupling – direct SmtpMailer construction | `src/ShopLite.Web/Controllers/OrdersController.cs` | 6 | S2 | Open |
| D-06 | Tight coupling – hard-coded API URL | `client/shoplite-client/src/app/orders/order-list.component.ts` and `client/shoplite-client/src/app/products/product-list.component.ts` | 6 | S3 | Open |
| D-05 | Feature envy – calculating totals using order.Lines | `src/ShopLite.Web/Controllers/OrdersController.cs` | 4 | S2 | Open |
| D-07 | Duplicate block – statusLabel and formatTotal | `client/shoplite-client/src/app/orders/order-list.component.ts` and `client/shoplite-client/src/app/products/product-list.component.ts` | 4 | S3 | Open |
| D-08 | Magic number – 500 threshold and status values | `client/shoplite-client/src/app/orders/order-list.component.ts` and `client/shoplite-client/src/app/products/product-list.component.ts` | 3 | S3 | Open |