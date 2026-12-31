# 5. Breaking up a screen

The loan car screens were in one file with 742 lines. It built SQL from strings, ran it, filtered in memory, sorted and prepared the page. [Here is a piece of it](before.cs). You couldn't change one thing and be sure that nothing else changed.

I split it by what it does:

- joins went to a view
- filters to [the repository](LoanCarStatusRepository.cs)
- paging and sorting to [the code shared by all lists](../07-lists)
- access to [the endpoints](LoanCarEndpoints.cs)
- the look of the page to Blazor

The old page loaded every reservation and split them in memory. Now the cars going out and the cars coming back are two queries, one page each. User input is always a parameter and never a part of the SQL.

The old page didn't get the new code. It was easier to write a new one than to fix it.
