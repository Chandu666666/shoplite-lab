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