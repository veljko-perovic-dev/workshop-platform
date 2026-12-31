# 4. Employee status

The workshop screen shows who is on time, who is late, who has nothing to do and who is absent. [The old procedure](before.sql) calculated it through temporary tables, and a view can't have those.

- **Each temporary table became a named step in [one query](after.sql):** open tasks, workload, status. It still reads from top to bottom, and SQL Server can plan it as a whole.
- **The day became a column.** A view can't take parameters, so it returns all seven days, and the code asks for the one it needs.
