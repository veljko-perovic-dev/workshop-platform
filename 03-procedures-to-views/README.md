# 3. Procedures to views

The system relied on the database for almost everything. The procedures were old and slow, and every new filter meant another parameter or another procedure.

I split each one in two. The joins became [a view](after.sql), and the parameters moved [to the code](WorkshopPlanningRepository.cs). [This](before.sql) is what it looked like before.

A view isn't faster by itself. The difference is that EF Core adds the filter, the sorting and the page to the same query, so the database returns only the rows that the screen shows. And one view serves many screens.

I didn't rewrite the joins in LINQ. They had been correct for years, and I changed only what was in the way.

Procedures that write data went completely to C#, like [this one](../06-stopping-work).
