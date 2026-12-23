# Edge-case prompt

Task: List test cases for the Checkout action of ShopLite.
Cover boundary values, invalid inputs and missing values
for the form fields id and code.

Facts:
- POST /Orders/Checkout with id (integer) and code (text)
- The only discount code is SAVE10
- Order status is 1 Open, 2 Paid or 3 Closed
- Known results: 302 success, 404 missing, 400 Closed

Output: A table with the columns Case, id, code and
Expected status. Give 8 rows at most.

Rules:
1. Mark each row whose status is a guess with the word Guess.
2. Keep every case runnable in Postman with one request.
3. Answer Needs check when the facts do not state a behavior.
