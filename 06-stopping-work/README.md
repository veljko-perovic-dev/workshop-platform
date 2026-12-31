# 6. Stopping work

A mechanic presses Start and Stop, and those hours go into the cost of the repair. In real life he goes to lunch without pressing Stop, works on two cars at once, or goes home and forgets.

These are business rules, so they moved from the database to C#:

- **Pauses are [cut out](Activity.cs) of the work.** From 11:00 to 14:00 with lunch at 12:30 becomes two pieces, 11:00 to 12:30 and 13:00 to 14:00. The plan then shows when he was really working.
- **[The night is a pause too](GetEmployeePausesHandler.cs).** The same rule covers a forgotten Stop, without a special case.
- **Parallel tasks share the time.** Two at once get 50% each, or one hour would be counted twice.

[The handler](StopEmployeeWorkHandler.cs) puts the steps together and saves everything at once.
