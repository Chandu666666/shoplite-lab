| ID | Category | Line(s) | Quoted evidence | Change cost | Verdict
|---|---|---:|---|---|---|
| 1 | Feature envy | 18–19 | `foreach (var line in order.Lines)`<br>`subtotal += line.UnitPrice * line.Quantity;` | Medium | Verified
| 2 | Duplicate block | 18–19, 33–34 | `foreach (var line in order.Lines)`<br>`subtotal += line.UnitPrice * line.Quantity;` | Low | Verified
| 3 | Long method | 28–48 | `var order = await _db.Orders.Include(o => o.Lines).FirstOrDefaultAsync(o => o.Id == id);`<br>`...`<br>`await mailer.SendAsync(order.CustomerEmail, $"Order {order.Id} total: {order.Total:C}");` | Needs check | Verified
| 4 | Magic number | 30, 43 | `if (order.Status == 3) return BadRequest("Closed");`<br>`order.Status = 2;` | Low | Verified
| 5 | Magic number | 20, 42 | `ViewBag.Total = subtotal + subtotal * 0.08m;`<br>`order.Total = (subtotal - discount) * 1.08m;` | Low | Verified
| 6 | Magic number | 37–40 | `subtotal > 100`<br>`discount = subtotal * 0.1m;`<br>`order.Lines.Count > 5`<br>`discount = 5;` | Low | Verified
| 7 | Feature envy | 33–43 | `foreach (var line in order.Lines)`<br>`subtotal += line.UnitPrice * line.Quantity;`<br>`if (code == "SAVE10" && subtotal > 100)`<br>`else if (order.Lines.Count > 5)`<br>`order.Total = (subtotal - discount) * 1.08m;`<br>`order.Status = 2;` | Medium | Verified
| 8 | Tight coupling | 46–47 | `var mailer = new SmtpMailer("smtp.example.test");`<br>`await mailer.SendAsync(order.CustomerEmail, $"Order {order.Id} total: {order.Total:C}");` | Medium | Verified


## Copilot: OrdersApiController.

Smell	Line(s)	Evidence Status
Long method	38-52	public async Task<IActionResult> Checkout(int id, [FromQuery] string? code) followed by lookup, status validation, subtotal calculation, discount logic, tax, persistence, and email sending. | Verified
Feature envy	44-48	The method primarily operates on order.Lines, order.Status, and order.Total rather than controller state. | verified
Magic number	42, 46-48	order.Status == 3; subtotal > 100; subtotal * 0.10m; order.Status = 2; (subtotal - discount) * 1.08m. | Verified
Duplicate block	33, 41	if (order == null) return NotFound(); is repeated in GetById and Checkout. | Verified
Duplicate block	17, 32, 40	_db.Orders.Include(x => x.Lines) is repeated across multiple methods. | Verified
Tight coupling	10, 12	OrdersApiController(ShopLiteDbContext db) and _db = db directly couple the controller to ShopLiteDbContext. | verified
Tight coupling	50	var mailer = new SmtpMailer("smtp.example.test"); directly constructs a concrete email implementation. | Verified


## Cursor: list components 

Duplicated logic

Both are standalone list components that inject HttpClient, hold a typed row array plus error, and load in ngOnInit with the same subscribe pattern:

"private http = inject(HttpClient);"
"orders: OrderRow[] = [];" / "products: ProductRow[] = [];"
"error = '';"
"this.http.get<OrderRow[]>('https://localhost:5001/api/orders').subscribe({" / "this.http.get<ProductRow[]>('https://localhost:5001/api/products').subscribe({"
"this.orders = rows;" / "this.products = rows"
"this.error = 'Could not load orders. Check that the API is running.';" / "this.error = 'Could not load products. Check that the API is running.'"

Identical helpers (product-list even comments that they are copies):

"statusLabel(status: number): string {" then "if (status === 1) return 'Open';" "if (status === 2) return 'Paid';" "if (status === 3) return 'Closed';" "return 'Unknown';"
"formatTotal(value: number): string {" then "return '$' + (Math.round(value * 100) / 100).toFixed(2);"
Hard-coded values

API origin: "https://localhost:5001/api/orders" and "https://localhost:5001/api/products"
Status codes/labels: 1/'Open', 2/'Paid', 3/'Closed', 'Unknown'
Currency formatting: '$', 100, 2 in toFixed(2)
Thresholds: "return order.total > 500;" and "return product.stock < 5;"
Error copy: "Could not load orders. Check that the API is running." / "Could not load products. Check that the API is running."
Console string (orders only): "console.error('Orders API error:', err);"