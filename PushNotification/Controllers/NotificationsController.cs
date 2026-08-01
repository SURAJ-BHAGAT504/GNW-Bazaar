using GNW_Bazaar.Core.Interface.Services;
using GNW_Bazzar.Dto;
using Microsoft.AspNetCore.Mvc;

namespace PushNotification.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class NotificationsController(INotificationService notificationService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Broadcast([FromBody] NotificationDto request)
        {
            var response = await notificationService.BroadcastToAllUsersAsync(request);

            if (response.Value)
            {
                return Ok(new { Success = true, Message = "Notification sent to all users successfully." });
            }

            return StatusCode(500, new { Success = false, Error = "Failed to send notification." });
        }
    }
}
