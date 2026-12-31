using Workshop.Core.LoanCars;

namespace Workshop.Api.Endpoints;

public static class LoanCarEndpoints
{
    public static void MapLoanCarEndpoints(this WebApplication app)
    {
        // The two lists on the screen are separate requests. Going to the next page in one does not reload the other.
        app.MapPost("/loan-cars/going-out",
            async (PageRequest page, IGetLoanCarsGoingOutHandler handler, CancellationToken ct) =>
                await handler.HandleAsync(page, ct));

        app.MapPost("/loan-cars/coming-back",
            async (PageRequest page, IGetLoanCarsComingBackHandler handler, CancellationToken ct) =>
                await handler.HandleAsync(page, ct));
    }
}
