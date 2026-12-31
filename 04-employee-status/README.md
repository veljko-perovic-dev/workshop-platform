# 4. Employee status

The workshop screen shows who is on time, who is late, who has nothing to do and who is absent. [The procedure](before.sql) calculated it step by step, through temporary tables.

A view can't have temporary tables or parameters, so I couldn't just copy it. The steps became named parts of [one query](after.sql): open tasks, workload, status. You can still read them one by one, and SQL Server can now plan the whole query at once.

The procedure also received the day of the week. The view returns all seven days with the day as a column, and the code asks for the one it needs.
