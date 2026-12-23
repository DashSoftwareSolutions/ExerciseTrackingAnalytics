using Microsoft.AspNetCore.Mvc;

namespace ExerciseTrackingAnalytics.Controllers
{
    public class WeightController : Controller
    {
        [Route("/weight")]
        public IActionResult Index()
        {
            if (!(User?.Identity?.IsAuthenticated ?? false))
            {
                return Redirect("/");
            }

            return View();
        }
    }
}
