# Diff review prompt
Review this Git diff of the ShopLite lab application (.NET 11).
Task: Identify duplicated business logic that the refactoring missed, both in the changed files and in the existing methods or services they call.
Return one Markdown table with these columns:
ID	File	Line(s)	Quoted code	Why it duplicates
Rules:
•	Review the changed code and its relevant context.
•	Trace method calls from the changed code into the existing application code, including shared services, repositories and other controllers where relevant.
•	Compare implementations to identify business logic that is still duplicated across files or methods.
•	Do not assume that unchanged code is free of duplication simply because it does not appear in the diff.
•	If the diff does not contain enough information to verify a potential duplication, identify the exact file and method that require inspection. Mark the finding as Unverified and explain what must be compared.
•	Do not classify a finding as Rejected solely because the relevant implementation is outside the supplied diff.
•	Quote exact code from the diff or supplied context. Do not invent code, line numbers or file paths.
•	Report duplication only, not style, naming or unrelated code smells.
•	Do not report repeated code that is simply a legitimate call to an existing shared method.
•	Avoid reporting the same duplication more than once.
•	Do not suggest fixes, refactoring steps or new code.
•	If no duplication is identified, state: "No duplicated business logic was identified in the supplied evidence."
Important: Distinguish between confirmed duplication and potential duplication requiring further source-code inspection. Do not present an unverified finding as a confirmed defect.
Diff:
<paste the diff here>