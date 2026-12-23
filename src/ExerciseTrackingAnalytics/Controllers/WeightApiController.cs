using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using ExerciseTrackingAnalytics.BusinessLogic;
using ExerciseTrackingAnalytics.Extensions;
using ExerciseTrackingAnalytics.ViewModels;

namespace ExerciseTrackingAnalytics.Controllers
{
    [ApiController]
    [Route("api/weight")]
    [Authorize]
    public class WeightApiController : Controller
    {
        private readonly IWeightBusinessLogic _weightBusinessLogic;

        public WeightApiController(IWeightBusinessLogic weightBusinessLogic)
        {
            _weightBusinessLogic = weightBusinessLogic;
        }

        [HttpGet]
        public async Task<IActionResult> GetHistory()
        {
            var bizLogicResponse = await _weightBusinessLogic.GetHistory(HttpContext.User.GetUserId());

            return bizLogicResponse.IsSuccessful
                ? Ok(WeightHistoryResponseViewModel.FromModel(bizLogicResponse.Data!))
                : Failure(bizLogicResponse, "Error Fetching Weight History");
        }

        [HttpPut("entries/{date}")]
        public async Task<IActionResult> PutEntry([FromRoute] DateOnly date, [FromBody] WeightEntryRequestViewModel viewModel)
        {
            var bizLogicResponse = await _weightBusinessLogic.SaveEntry(HttpContext.User.GetUserId(), date, viewModel.TimeOfDay, viewModel.WeightInPounds);
            return bizLogicResponse.IsSuccessful ? NoContent() : Failure(bizLogicResponse, "Error Saving Weight");
        }

        [HttpDelete("entries/{date}")]
        public async Task<IActionResult> DeleteEntry([FromRoute] DateOnly date)
        {
            var bizLogicResponse = await _weightBusinessLogic.DeleteEntry(HttpContext.User.GetUserId(), date);
            return bizLogicResponse.IsSuccessful ? NoContent() : Failure(bizLogicResponse, "Error Deleting Weight");
        }

        [HttpPut("goals/{startDate}")]
        public async Task<IActionResult> PutGoal([FromRoute] DateOnly startDate, [FromBody] WeightGoalRequestViewModel viewModel)
        {
            var bizLogicResponse = await _weightBusinessLogic.SaveGoal(HttpContext.User.GetUserId(), startDate, viewModel.TargetDate, viewModel.TargetWeightInPounds);
            return bizLogicResponse.IsSuccessful ? NoContent() : Failure(bizLogicResponse, "Error Saving Weight Goal");
        }

        [HttpDelete("goals/{startDate}")]
        public async Task<IActionResult> DeleteGoal([FromRoute] DateOnly startDate)
        {
            var bizLogicResponse = await _weightBusinessLogic.DeleteGoal(HttpContext.User.GetUserId(), startDate);
            return bizLogicResponse.IsSuccessful ? NoContent() : Failure(bizLogicResponse, "Error Deleting Weight Goal");
        }

        private ObjectResult Failure(BusinessLogicResponse bizLogicResponse, string title)
        {
            var httpResponseStatusNum = (int)bizLogicResponse.GetHttpStatus();

            return Problem(
                bizLogicResponse.ErrorMessage,
                instance: HttpContext.Request.GetDisplayUrl(),
                statusCode: httpResponseStatusNum,
                title: title,
                type: $"https://developer.mozilla.org/en-US/docs/Web/HTTP/Status/{httpResponseStatusNum}");
        }
    }
}
