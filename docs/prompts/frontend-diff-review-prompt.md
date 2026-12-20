# Frontend diff review prompt

Review this git diff of the ShopLite Angular client.
Task: report problems that the refactor left behind.
Look only for: changed screen text or format, duplicate
templates or helpers, oversized components, leaky
services and the type "any".

Return one Markdown table with these columns:
| ID | File | Line(s) | Quoted code | Problem |

Rules:
- Quote exact code from the diff or its context lines.
- Stay inside client/shoplite-client. Suggest no change
  to Program.cs, DbContext or any C# file.
- Write "Needs check" when you are unsure.

Diff:
<paste the diff here>
