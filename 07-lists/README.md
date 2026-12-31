# 7. Lists

Most of this system is lists: repair orders, invoices, parts, loan cars. Each had its own way to page, sort and filter, and some loaded everything to show one page.

Now they all work the same way. The grid sends a [`PageRequest`](PageRequest.cs), and [one extension](PagingExtensions.cs) sorts, counts and reads the page in the database.

On the Blazor side, [`BaseApiClient`](BaseApiClient.cs) handles the token, the address and the JSON. A client for a new screen is [a few lines](LoanCarApiClient.cs).
