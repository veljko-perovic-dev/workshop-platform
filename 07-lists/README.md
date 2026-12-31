# 7. Lists

Most of this system is lists: repair orders, invoices, parts, loan cars. Each had its own way to page, sort and filter, and some loaded everything just to show one page.

- **All new lists work the same way.** The grid sends one [`PageRequest`](PageRequest.cs) that says which rows, in what order and with which filters.
- **[Paging happens in the database](PagingExtensions.cs).** Only the rows on the screen are loaded.
- **A new list needs [a few lines](LoanCarApiClient.cs).** [`BaseApiClient`](BaseApiClient.cs) already handles the token, the address and the JSON.
