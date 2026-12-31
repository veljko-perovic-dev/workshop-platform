using System.Threading.Tasks;
using System.Web.Mvc;
using Workshop.Core.Planning;

namespace Workshop.Legacy.Controllers
{
    /// <summary>
    /// The old application, .NET Framework 4.8. The page and its address are the same as before.
    /// Only the source of the data changed.
    /// </summary>
    public class PlanningController : AuthBaseController
    {
        private readonly IGetWorkshopPlanningHandler _getPlanning;

        public PlanningController(IGetWorkshopPlanningHandler getPlanning)
        {
            _getPlanning = getPlanning;
        }

        public async Task<ActionResult> GetPlanning(int siteId)
        {
            var planning = await _getPlanning.HandleAsync(siteId);

            return Json(planning, JsonRequestBehavior.AllowGet);
        }
    }
}
