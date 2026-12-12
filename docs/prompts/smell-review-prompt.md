# Code smell review prompt

You are reviewing code from the ShopLite lab application.
Stack: ASP.NET Core MVC (.NET 11, C#) and Angular 22 (TypeScript).

Task: identify only these code smells: Long method, Feature envy, Magic number, Duplicate block, Tight coupling.

Return a Markdown table with these columns: ID, Category, Line(s), Quoted evidence, Change cost.

Rules:
- Quote the exact code that supports each finding.
- Use line numbers from the supplied numbered excerpt.
- Write `Needs check` when evidence is incomplete.
- Describe problems only; do not suggest fixes or generate replacement code.
- Do not infer a smell from a name alone.

File: <relative path>
<paste the numbered excerpt here>
