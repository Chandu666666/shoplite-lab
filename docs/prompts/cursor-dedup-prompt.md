# Cursor multi-file edit prompt

Find every place in src/ShopLite.Web/Controllers that loads
one order with its Lines by Id, using Include and
FirstOrDefaultAsync. Replace that query with the helper
FindWithLinesAsync(id), called on the DbContext field that
the file already uses. The helper is in OrderQueries.cs.

Rules:
- Edit only files in src/ShopLite.Web/Controllers.
- Add "using ShopLite.Web.Data;" only where it is missing.
- Keep every status code, redirect, JSON key and view name.
- Change no other lines and rename nothing.
- Then list, without editing, any other repeated code that
  maps an Order to JSON.
- Show the changes file by file for review.
