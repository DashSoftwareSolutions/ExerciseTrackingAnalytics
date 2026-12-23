using Microsoft.AspNetCore.Mvc;
using ExerciseTrackingAnalytics.Models;

namespace ExerciseTrackingAnalytics.Controllers
{
    public class ExerciseController : Controller
    {
        [Route("/exercise/{period?}")]
        public IActionResult Index([FromRoute] StatisticsPeriod period = StatisticsPeriod.Week)
        {
            if (!(User?.Identity?.IsAuthenticated ?? false))
            {
                return Redirect("/");
            }

            return ModelState.IsValid ? View(period) : NotFound();
        }
    }
}
